import {isValidSvg, isValidSvgFallback} from "@/lib/utils/index";
import {expect, test, describe} from "@jest/globals";

// Arrange
const minimal = `<svg></svg>`
const withAttributes = `<svg width="100" height="100"></svg>`
const withContent = `<svg><circle cx="10" cy="10" r="5"/></svg>`
const withXmlHeader = `<?xml version="1.0"?><svg></svg>`
const missingClose = `<svg>`
const html = `<div></div>`
const string = 'This is not an SVG';
const emptyString = '';
const number = 123;
const undefined = null;

describe("isValidSvg", () => {
    test("Returns true for minimal valid svg", () => {
        // Act
        const output = isValidSvg(minimal);

        // Assert
        expect(output).toBe(true);
    })

    test("Returns true for valid svg with attributes", () => {
        // Act
        const output = isValidSvg(withAttributes);

        // Assert
        expect(output).toBe(true);
    })

    test("Returns true for valid svg with content", () => {
        // Act
        const output = isValidSvg(withContent);

        // Assert
        expect(output).toBe(true);
    })

    test("Returns true for valid svg with xml header", () => {
        // Act
        const output = isValidSvg(withXmlHeader);

        // Assert
        expect(output).toBe(true);
    })

    test("Returns false for invalid svg with missing closing tag", () => {
        // Act
        const output = isValidSvg(missingClose);

        // Assert
        expect(output).toBe(false);
    })

    test("Returns false for html", () => {
        // Act
        const output = isValidSvg(html);

        // Assert
        expect(output).toBe(false);
    })

    test("Returns false for string", () => {
        // Act
        const output = isValidSvg(string);

        // Assert
        expect(output).toBe(false);
    })

    test("Returns false for empty string", () => {
        // Act
        const output = isValidSvg(emptyString);

        // Assert
        expect(output).toBe(false);
    })

    test("Returns false for number", () => {
        // Act
        const output = isValidSvg(number);

        // Assert
        expect(output).toBe(false);
    })

    test("Returns false for null", () => {
        // Act
        const output = isValidSvg(undefined);

        // Assert
        expect(output).toBe(false);
    })
})

describe("isValidSvgFallback", () => {
    test("Returns true for minimal valid svg", () => {
        // Act
        const output = isValidSvgFallback(minimal);

        // Assert
        expect(output).toBe(true);
    })

    test("Returns true for valid svg with attributes", () => {
        // Act
        const output = isValidSvgFallback(withAttributes);

        // Assert
        expect(output).toBe(true);
    })

    test("Returns true for valid svg with content", () => {
        // Act
        const output = isValidSvgFallback(withContent);

        // Assert
        expect(output).toBe(true);
    })

    test("Returns true for valid svg with xml header", () => {
        // Act
        const output = isValidSvgFallback(withXmlHeader);

        // Assert
        expect(output).toBe(true);
    })

    test("Returns false for invalid svg with missing closing tag", () => {
        // Act
        const output = isValidSvgFallback(missingClose);

        // Assert
        expect(output).toBe(false);
    })

    test("Returns false for html", () => {
        // Act
        const output = isValidSvgFallback(html);

        // Assert
        expect(output).toBe(false);
    })

    test("Returns false for string", () => {
        // Act
        const output = isValidSvgFallback(string);

        // Assert
        expect(output).toBe(false);
    })

    test("Returns false for empty string", () => {
        // Act
        const output = isValidSvgFallback(emptyString);

        // Assert
        expect(output).toBe(false);
    })

    test("Returns false for number", () => {
        // Act
        const output = isValidSvgFallback(number);

        // Assert
        expect(output).toBe(false);
    })

    test("Returns false for null", () => {
        // Act
        const output = isValidSvgFallback(undefined);

        // Assert
        expect(output).toBe(false);
    })
})