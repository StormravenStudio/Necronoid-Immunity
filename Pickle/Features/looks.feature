@looks @no-fixture
Feature: how Necronoid Immunity's options page looks
  Options, Mod settings, Necronoid Immunity (PRD section 7). One picture for each state the page
  can be in. The page should show all three settings with a short explanation of each, all readable
  and nothing cut off. These run at the main menu, where no game ticks pass: the open, click and
  drag steps wait until the page has been drawn again.

  Scenario: Look - the options page as it comes, raids on and immunity speed 50 percent
    Given the Necronoid Immunity options are at their defaults
    When I open the Necronoid Immunity options
    Then the options page shows the rarer swarm raids checkbox on
    And the options page shows the immunity speed at 50 percent
    And I take a screenshot "options-default"
    And I close the Necronoid Immunity options

  Scenario: Look - the options page with rarer swarm raids off
    Given the Necronoid Immunity options are at their defaults
    When I open the Necronoid Immunity options
    And I click the rarer swarm raids checkbox
    Then the options page shows the rarer swarm raids checkbox off
    And I take a screenshot "options-raids-off"
    And I close the Necronoid Immunity options

  Scenario: Look - the options page with immunity speed at its lowest
    Given the Necronoid Immunity options are at their defaults
    When I open the Necronoid Immunity options
    And I drag the immunity speed slider to 20 percent
    Then the options page shows the immunity speed at 20 percent
    And I take a screenshot "options-speed-20"
    And I close the Necronoid Immunity options

  Scenario: Look - the options page with immunity speed at its highest
    Given the Necronoid Immunity options are at their defaults
    When I open the Necronoid Immunity options
    And I drag the immunity speed slider to 200 percent
    Then the options page shows the immunity speed at 200 percent
    And I take a screenshot "options-speed-200"
    And I close the Necronoid Immunity options
