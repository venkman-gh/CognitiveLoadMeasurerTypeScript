import { validateFirstName, validateLastName } from "@/lib/utils/researcher";
import { expect, test, describe } from "@jest/globals";

test("validateFirstName, Empty 🐸", () => {
    //Arrange
    const input = ''
    const expected = 'First name is required'
    //Act
    const act = validateFirstName(input)
    //Assert
    expect(act).toBe(expected)
})


test("validateFirstName, Spaces only", () => {
    expect(validateFirstName("   ")).toBe('First name is required');
})

describe('validateFirstName', () => {
    test.each([
        // ['Empty 🐸', '', 'First name is required'],
        // ['Spaces only', '   ', 'First name is required'],
        ['Too long', 'a'.repeat(101), 'First name must be 100 characters or less'],
        ['Digits', 'John2', 'First name contains invalid characters'],
        ['Symbol', '@John', 'First name contains invalid characters'],
        ['Double hyphen', 'John--Doe', 'First name contains invalid characters'],
        ['Valid simple', 'John', null],
        ['Valid hyphen', 'Mary-Jane', null],
        ['Space in name', 'Mary Jane', 'First name contains invalid characters'],
    ])('%s: "%s"', (_title, input, expected) => {
        expect(validateFirstName(input)).toBe(expected);
    });
});

describe('validateLastName', () => {
    test.each([
        ['Empty', '', 'Last name is required'],
        ['Spaces only', '   ', 'Last name is required'],
        ['Too long', 'a'.repeat(101), 'Last name must be 100 characters or less'],
        ['Digits', 'John2', 'Last name contains invalid characters'],
        ['Symbol', '@John', 'Last name contains invalid characters'],
        ['Double hyphen', 'John--Doe', 'Last name contains invalid characters'],
        ['Valid simple', 'John', null],
        ['Valid hyphen', 'Mary-Jane', null],
    ])('%s: "%s"', (_title, input, expected) => {
        expect(validateLastName(input)).toBe(expected);
    });
});




