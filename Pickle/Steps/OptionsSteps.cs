using System;
using System.Collections.Generic;
using System.IO;
using System.Linq.Expressions;
using System.Reflection;
using System.Threading.Tasks;
using HarmonyLib;
using RimWorks.Pickle;
using RimWorks.Pickle.Runtime;
using RimWorld;
using UnityEngine;
using Verse;

namespace NecronoidImmunity.Steps
{
    /// <summary>
    /// The options page and the options file. What the page shows is read from the game's own widget
    /// calls as it draws, and it is clicked and dragged through the same calls.
    ///
    /// Pickle can call steps off the main thread, so all game access is inside OnMain.
    /// </summary>
    [PickleSteps]
    public class OptionsSteps
    {
        private const string HarmonyId = "stormravenstudio.necronoidimmunity.steps";
        private const int DrawFrames = 5;
        private const string ContagionPackageId = "CheaterEater.Contagion";

        private static bool watching;
        private static bool drawingPage;

        // What the page drew.
        private static bool? checkboxShown;
        private static bool? contagiousShown;
        private static bool contagiousDisabled;
        private static float? sliderShown;
        private static readonly HashSet<string> Texts = new HashSet<string>();

        // What to do to the page the next time it draws.
        private static bool clickCheckbox;
        private static bool clickContagious;
        private static float? dragTo;

        /// <summary>The options file as it was before the scenario; null if there was none.</summary>
        private static byte[] fileBefore;
        private static bool fileKept;

        /// <summary>The options the game held when the file was kept.</summary>
        private static bool raidsBefore;
        private static int speedBefore;
        private static bool contagiousBefore;

        private static NecronoidImmunitySettings readBack;

        [AfterScenario]
        public Task CloseAndRestore(PickleContext ctx)
        {
            return OnMain(() =>
            {
                clickCheckbox = false;
                clickContagious = false;
                dragTo = null;
                readBack = null;
                if (watching)
                {
                    new Harmony(HarmonyId).UnpatchAll(HarmonyId);
                    watching = false;
                }
                if (!fileKept)
                {
                    return;
                }

                // Closing writes the options, so it comes before the file is put back.
                Find.WindowStack?.TryRemove(typeof(Dialog_ModSettings), false);
                if (fileBefore != null)
                {
                    File.WriteAllBytes(SettingsFile(), fileBefore);
                }
                else
                {
                    File.Delete(SettingsFile());
                }
                fileKept = false;

                // Defs stay changed across save loads, so later scenarios get the player's options back.
                NecronoidImmunityMod.Settings.rarerSwarmRaids = raidsBefore;
                NecronoidImmunityMod.Settings.immunitySpeedPercent = speedBefore;
                NecronoidImmunityMod.Settings.contagious = contagiousBefore;
                DefSettings.Apply();
            });
        }

        // --- the options and their file -----------------------------------------------------------

        [Given("the Necronoid Immunity options are at their defaults")]
        public Task AtDefaults(PickleContext ctx)
        {
            return OnMain(() =>
            {
                KeepFile();
                NecronoidImmunityMod.Settings.ResetToDefaults();
                DefSettings.Apply();
            });
        }

        /// <summary>Removes the file but applies nothing: what the game holds must be what startup
        /// put there.</summary>
        [Given("no Necronoid Immunity options file exists")]
        public Task NoFile(PickleContext ctx)
        {
            return OnMain(() =>
            {
                NecronoidImmunitySettings settings = NecronoidImmunityMod.Settings;
                NecronoidImmunitySettings defaults = new NecronoidImmunitySettings();
                ctx.Require(settings.rarerSwarmRaids == defaults.rarerSwarmRaids
                        && settings.immunitySpeedPercent == defaults.immunitySpeedPercent
                        && settings.contagious == defaults.contagious,
                    "the game holds changed options (from the player's file or an earlier step); move "
                    + SettingsFile() + " away and start the game again");
                KeepFile();
                File.Delete(SettingsFile());
                ctx.Require(!File.Exists(SettingsFile()), "the options file is still there");
            });
        }

        [When("the Necronoid Immunity options file is read again")]
        public Task ReadAgain(PickleContext ctx)
        {
            return OnMain(() =>
            {
                ctx.Assert(File.Exists(SettingsFile()), "there is no options file at " + SettingsFile());
                Mod mod = TheMod();
                readBack = LoadedModManager.ReadModSettings<NecronoidImmunitySettings>(
                    mod.Content.FolderName, mod.GetType().Name);
            });
        }

        [Then("the options read from the file have rarer swarm raids {word} and immunity speed {int} percent")]
        public Task ReadFromFile(PickleContext ctx, string word, int percent)
        {
            return OnMain(() =>
            {
                bool wanted = OnOrOff(ctx, word);
                ctx.Require(readBack != null, "the options file has not been read");
                ctx.Assert(readBack.rarerSwarmRaids == wanted && readBack.immunitySpeedPercent == percent,
                    $"the file has rarer swarm raids {(readBack.rarerSwarmRaids ? "on" : "off")} and immunity speed "
                    + $"{readBack.immunitySpeedPercent} percent");
            });
        }

        // --- the page -----------------------------------------------------------------------------

        [When("I open the Necronoid Immunity options")]
        public async Task Open(PickleContext ctx)
        {
            await OnMain(() =>
            {
                KeepFile();
                Watch();
                Find.WindowStack.Add(new Dialog_ModSettings(TheMod()));
            });
            await Redraw(ctx);
            await OnMain(() => ctx.Assert(checkboxShown.HasValue && sliderShown.HasValue,
                "the options page did not draw its checkbox and slider"));
        }

        [When("I close the Necronoid Immunity options")]
        public async Task Close(PickleContext ctx)
        {
            await OnMain(() => ctx.Require(Find.WindowStack.TryRemove(typeof(Dialog_ModSettings), false),
                "the options window was not open"));
            await ctx.WaitFrames(DrawFrames);
        }

        [When("I click the rarer swarm raids checkbox")]
        public async Task Click(PickleContext ctx)
        {
            await OnMain(() =>
            {
                RequireOpen(ctx);
                clickCheckbox = true;
            });
            await Redraw(ctx);
            await OnMain(() => ctx.Assert(!clickCheckbox, "the checkbox was not drawn again"));
            // Once more, so that what is shown is what came of it.
            await Redraw(ctx);
        }

        [When("I drag the immunity speed slider to {int} percent")]
        public async Task Drag(PickleContext ctx, int percent)
        {
            await OnMain(() =>
            {
                RequireOpen(ctx);
                dragTo = percent;
            });
            await Redraw(ctx);
            await OnMain(() => ctx.Assert(!dragTo.HasValue, "the slider was not drawn again"));
            await Redraw(ctx);
        }

        [Then("the options page shows the rarer swarm raids checkbox {word}")]
        public Task ShowsCheckbox(PickleContext ctx, string word)
        {
            return OnMain(() =>
            {
                bool wanted = OnOrOff(ctx, word);
                RequireOpen(ctx);
                ctx.Assert(checkboxShown == wanted, "the checkbox is " + (checkboxShown == true ? "on" : "off"));
            });
        }

        [Then("the options page shows the immunity speed at {int} percent")]
        public Task ShowsSpeed(PickleContext ctx, int percent)
        {
            return OnMain(() =>
            {
                RequireOpen(ctx);
                ctx.Assert(sliderShown == percent, "the slider is at " + sliderShown);
                string label = "NI_ImmunitySpeed".Translate(percent);
                ctx.Assert(Texts.Contains(label), $"no text \"{label}\"; drawn: {string.Join("; ", Texts)}");
            });
        }

        // --- the contagious option ----------------------------------------------------------------

        [Given("Contagion is running")]
        public Task ContagionRunning(PickleContext ctx)
        {
            return OnMain(() => ctx.Assert(ModsConfig.IsActive(ContagionPackageId), "Contagion is not active"));
        }

        [Given("Contagion is not running")]
        public Task ContagionNotRunning(PickleContext ctx)
        {
            return OnMain(() => ctx.Assert(!ModsConfig.IsActive(ContagionPackageId), "Contagion is active"));
        }

        [Given("the game holds the contagious option {word}")]
        public Task Holds(PickleContext ctx, string word)
        {
            return OnMain(() =>
            {
                bool wanted = OnOrOff(ctx, word);
                bool held = NecronoidImmunityMod.Settings.contagious;
                ctx.Assert(held == wanted, "the game holds the option " + (held ? "on" : "off"));
            });
        }

        [Then("the options read from the file have the contagious option {word}")]
        public Task ContagiousFromFile(PickleContext ctx, string word)
        {
            return OnMain(() =>
            {
                bool wanted = OnOrOff(ctx, word);
                ctx.Require(readBack != null, "the options file has not been read");
                ctx.Assert(readBack.contagious == wanted,
                    "the file has the contagious option " + (readBack.contagious ? "on" : "off"));
            });
        }

        /// <summary>No effect on a greyed-out box, as for a player.</summary>
        [When("I click the contagious checkbox")]
        public async Task ClickContagious(PickleContext ctx)
        {
            await OnMain(() =>
            {
                RequireOpen(ctx);
                clickContagious = true;
            });
            await Redraw(ctx);
            await OnMain(() => ctx.Assert(!clickContagious, "the contagious checkbox was not drawn again"));
            await Redraw(ctx);
        }

        [Then("the options page shows the contagious checkbox {word}")]
        public Task ShowsContagious(PickleContext ctx, string word)
        {
            return OnMain(() =>
            {
                bool wanted = OnOrOff(ctx, word);
                RequireContagiousDrawn(ctx);
                ctx.Assert(contagiousShown == wanted,
                    "the contagious checkbox is " + (contagiousShown == true ? "on" : "off"));
            });
        }

        [Then("the contagious checkbox is greyed out")]
        public Task GreyedOut(PickleContext ctx)
        {
            return OnMain(() =>
            {
                RequireContagiousDrawn(ctx);
                ctx.Assert(contagiousDisabled, "the contagious checkbox can be clicked");
            });
        }

        [Then("the contagious checkbox is not greyed out")]
        public Task NotGreyedOut(PickleContext ctx)
        {
            return OnMain(() =>
            {
                RequireContagiousDrawn(ctx);
                ctx.Assert(!contagiousDisabled, "the contagious checkbox is greyed out");
            });
        }

        [Then("the options page shows the text {string}")]
        public Task ShowsText(PickleContext ctx, string key)
        {
            return OnMain(() =>
            {
                string text = Keyed(ctx, key);
                ctx.Assert(Texts.Contains(text), $"no text \"{text}\"; drawn: {string.Join("; ", Texts)}");
            });
        }

        [Then("the options page does not show the text {string}")]
        public Task DoesNotShowText(PickleContext ctx, string key)
        {
            return OnMain(() =>
            {
                string text = Keyed(ctx, key);
                ctx.Assert(!Texts.Contains(text), $"the page shows \"{text}\"");
            });
        }

        // --- helpers ------------------------------------------------------------------------------

        /// <summary>The translation of a key on the open page. A missing key is broken setup, or
        /// "does not show" would pass for any misspelling.</summary>
        private static string Keyed(PickleContext ctx, string key)
        {
            RequireOpen(ctx);
            ctx.Require(Texts.Count > 0, "the options page did not draw any text");
            ctx.Require(key.CanTranslate(), "no translation for " + key);
            return key.Translate();
        }

        private static void RequireContagiousDrawn(PickleContext ctx)
        {
            RequireOpen(ctx);
            ctx.Require(contagiousShown.HasValue, "the contagious checkbox was not drawn");
        }

        private static Task OnMain(Action work)
        {
            var tcs = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
            PickleDriver.Post(() =>
            {
                try
                {
                    work();
                    tcs.SetResult(true);
                }
                catch (Exception ex)
                {
                    tcs.SetException(ex);
                }
            });
            return tcs.Task;
        }

        private static bool OnOrOff(PickleContext ctx, string word)
        {
            ctx.Require(word == "on" || word == "off", "on or off, not " + word);
            return word == "on";
        }

        private static void RequireOpen(PickleContext ctx) =>
            ctx.Require(Find.WindowStack.IsOpen(typeof(Dialog_ModSettings)), "the options window is not open");

        private static Mod TheMod() => LoadedModManager.GetMod<NecronoidImmunityMod>();

        private static string SettingsFile()
        {
            Mod mod = TheMod();
            return (string)AccessTools.Method(typeof(LoadedModManager), "GetSettingsFilename")
                .Invoke(null, new object[] { mod.Content.FolderName, mod.GetType().Name });
        }

        /// <summary>The options file is the player's own, so it is put back after the scenario.</summary>
        private static void KeepFile()
        {
            if (fileKept)
            {
                return;
            }
            string path = SettingsFile();
            fileBefore = File.Exists(path) ? File.ReadAllBytes(path) : null;
            raidsBefore = NecronoidImmunityMod.Settings.rarerSwarmRaids;
            speedBefore = NecronoidImmunityMod.Settings.immunitySpeedPercent;
            contagiousBefore = NecronoidImmunityMod.Settings.contagious;
            fileKept = true;
        }

        // --- watching the page draw ---------------------------------------------------------------

        private static async Task Redraw(PickleContext ctx)
        {
            await OnMain(() =>
            {
                checkboxShown = null;
                contagiousShown = null;
                sliderShown = null;
                Texts.Clear();
            });
            await ctx.WaitFrames(DrawFrames);
        }

        private static void Watch()
        {
            if (watching)
            {
                return;
            }
            var harmony = new Harmony(HarmonyId);
            bool flag = false;
            harmony.Patch(
                AccessTools.Method(typeof(NecronoidImmunityMod), nameof(NecronoidImmunityMod.DoSettingsWindowContents)),
                prefix: Own(nameof(PageStarts)), finalizer: Own(nameof(PageEnds)));
            // Both boxes come through here: the listing's checkbox draws with it too.
            harmony.Patch(Called(() => Widgets.CheckboxLabeled(default(Rect), "", ref flag, false, null, null, false, false)),
                prefix: Own(nameof(CheckboxDrawn)));
            harmony.Patch(Called(() => Widgets.HorizontalSlider(default(Rect), 0f, 0f, 1f, false, null, null, null, -1f)),
                prefix: Own(nameof(SliderDrawn)), postfix: Own(nameof(SliderMoved)));
            harmony.Patch(AccessTools.Method(typeof(Widgets), nameof(Widgets.Label), new[] { typeof(Rect), typeof(string) }),
                prefix: Own(nameof(TextDrawn)));
            watching = true;
        }

        private static MethodInfo Called(Expression<Action> call) => ((MethodCallExpression)call.Body).Method;

        private static HarmonyMethod Own(string name) => new HarmonyMethod(typeof(OptionsSteps), name);

        private static void PageStarts() => drawingPage = true;

        private static void PageEnds() => drawingPage = false;

        /// <summary>A click is the box's value turned over before the game draws it.</summary>
        private static void CheckboxDrawn(object[] __args)
        {
            if (!drawingPage)
            {
                return;
            }
            // (rect, label, ref checkOn, disabled, ...), told apart by the label.
            string label = (string)__args[1];
            if (label == (string)"NI_RarerRaids".Translate())
            {
                if (clickCheckbox)
                {
                    clickCheckbox = false;
                    __args[2] = !(bool)__args[2];
                }
                checkboxShown = (bool)__args[2];
            }
            else if (label == (string)"NI_Contagious".Translate())
            {
                contagiousDisabled = (bool)__args[3];
                if (clickContagious)
                {
                    clickContagious = false;
                    if (!contagiousDisabled)
                    {
                        __args[2] = !(bool)__args[2];
                    }
                }
                contagiousShown = (bool)__args[2];
            }
        }

        private static void SliderDrawn(object[] __args)
        {
            if (drawingPage)
            {
                sliderShown = (float)__args[1];
            }
        }

        private static void SliderMoved(ref float __result)
        {
            if (drawingPage && dragTo.HasValue)
            {
                __result = dragTo.Value;
                dragTo = null;
            }
        }

        private static void TextDrawn(object[] __args)
        {
            if (drawingPage && __args[1] is string text)
            {
                Texts.Add(text);
            }
        }
    }
}
