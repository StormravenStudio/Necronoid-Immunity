@smoke @no-fixture
Feature: Necronoid Immunity loads cleanly

  Scenario: the mod is loaded after The Army Of Fetid Corpses
    Then mod "stormravenstudio.necronoidimmunity" is loaded
    And mod "stormravenstudio.necronoidimmunity" loads after "zal.taofc"

  Scenario: the infection this mod patches exists
    Then def "Necronoid_InfectionOne" exists

  Scenario: the game starts without errors
    Then no errors were logged while the game started
