import {calculateGridComplexity, generateRandomSolution} from "../src/lib/utils/index.js";
import { expect, test} from "@jest/globals";

test("generateRandomSolution, valid", () => {
    //Arrange
    const rows = 5
    const columns = 5

    //Act
    const result = generateRandomSolution(rows, columns)

    //Assert
    expect(result.row).toBeGreaterThanOrEqual(0);
    expect(result.row).toBeLessThanOrEqual(rows-1);
    expect(result.column).toBeGreaterThanOrEqual(0);
    expect(result.column).toBeLessThanOrEqual(columns-1);
})

// Author: Quintin
// Date: 2025-10-28
// Changed tests to work with new error handling


test("generateRandomSolution, invalid range", () => {
    const rows = -5;
    const columns = 5;

    expect(() => generateRandomSolution(rows, columns)).toThrow(RangeError);
});

test("generateRandomSolution, decimal", () => {
    const rows = 0.5;
    const columns = 5;

    expect(() => generateRandomSolution(rows, columns)).toThrow(TypeError);
});


test("generateRandomSolution, very very big number", () => {
    //Arrange
    const rows = Math.pow(2, 64)
    const columns = Math.pow(2, 64)

    //Act
    const result = generateRandomSolution(rows, columns)

    //Assert
    expect(result.row).toBeGreaterThanOrEqual(0);
    expect(result.row).toBeLessThanOrEqual(rows-1);
    expect(result.column).toBeGreaterThanOrEqual(0);
    expect(result.column).toBeLessThanOrEqual(columns-1);
})