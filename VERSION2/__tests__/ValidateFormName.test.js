import { formatFirstName, formatLastName } from "@/lib/utils/researcher";
import { expect, test, describe } from "@jest/globals";

describe('formatFirstName', () => {
    test.each([
        ['single lowercase', 'a', 'A'],
        ['leading/trailing spaces', '  john  ', 'John'],
        ['lowercase', 'john', 'John'],
        ['hyphen lowercase', 'mary-jane', 'Mary-Jane'],
        ["apostrophe lowercase", "o’neill", "O’Neill"],
        ['mixed-case', 'mArY-janE', 'Mary-Jane'],
    ])('%s: "%s" -> "%s"', (_title, input, expected) => {
        expect(formatFirstName(input)).toBe(expected);
    });
});

describe('formatLastName', () => {
    test.each([
        ['single lowercase', 'a', 'A'],
        ['leading/trailing spaces', '  john  ', 'John'],
        ['lowercase', 'john', 'John'],
        ['hyphen lowercase', 'mary-jane', 'Mary-Jane'],
        ["apostrophe lowercase", "o’neill", "O’Neill"],
        ['mixed-case', 'mArY-janE', 'Mary-Jane'],
        ['compound spaces', 'Van der bar', 'Van der Bar'],
        ['compound spaces 2', 'van der sar', 'van der Sar'],
    ])('%s: "%s" -> "%s"', (_title, input, expected) => {
        expect(formatLastName(input)).toBe(expected);
    });
});