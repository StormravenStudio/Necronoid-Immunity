@without-contagion @no-fixture
Feature: the contagious option without the Contagion mod
  PRD sections 7 and 7.3 (task T6). Only for a setup WITHOUT Contagion: run with
  -Filter @without-contagion, or as part of a run of this mod's tests in such a setup.
  What the option does with Contagion is tested in the studio's local test harness.

  Scenario: Without Contagion - the mod loads cleanly and the option is off
    Then Contagion is not running
    And mod "stormravenstudio.necronoidimmunity" is loaded
    And the game holds the contagious option off
    And no errors were logged while the game started

  Scenario: Without Contagion - the option is greyed out, says what it needs and cannot be ticked
    Given Contagion is not running
    And the Necronoid Immunity options are at their defaults
    When I open the Necronoid Immunity options
    Then the options page shows the contagious checkbox off
    And the contagious checkbox is greyed out
    And the options page shows the text "NI_ContagiousNeedsContagion"
    And the options page does not show the text "NI_ContagiousRestart"
    When I click the contagious checkbox
    Then the options page shows the contagious checkbox off
    And the game holds the contagious option off
    And the options page does not show the text "NI_ContagiousRestart"
    And I close the Necronoid Immunity options

  @looks
  Scenario: Look - the options page without Contagion, the contagious option greyed out
    Given Contagion is not running
    And the Necronoid Immunity options are at their defaults
    When I open the Necronoid Immunity options
    Then the contagious checkbox is greyed out
    And I take a screenshot "options-contagious-no-contagion"
    And I close the Necronoid Immunity options
