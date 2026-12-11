Feature: Blood Pressure Classification
    As a user of the blood pressure calculator
    I want to calculate my blood pressure category
    So that I can understand my readings

    Scenario Outline: Calculate blood pressure category
        Given a systolic reading of <systolic>
        And a diastolic reading of <diastolic>
        When the blood pressure is calculated
        Then the category should be <category>

        Examples:
            | systolic | diastolic | category |
            | 80       | 50        | Low      |
            | 100      | 60        | Ideal    |
            | 120      | 75        | PreHigh  |
            | 110      | 80        | PreHigh  |
            | 140      | 70        | High     |
            | 130      | 90        | High     |
            | 89       | 59        | Low      |
            | 119      | 79        | Ideal    |
            | 139      | 89        | PreHigh  |
            | 190      | 100       | High     |