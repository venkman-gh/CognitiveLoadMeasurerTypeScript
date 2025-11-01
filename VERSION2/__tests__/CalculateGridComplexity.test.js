import {calculateGridComplexity} from "../src/lib/utils/index.js";
import { expect, test} from "@jest/globals";

test("calculateGridComplexity, valid", () => {
    //Arrange
    const rows = 5
    const columns = 5
    const baselineSize = 100
    const expected = 0.3

    //Act
    const result = calculateGridComplexity(rows, columns, baselineSize)

    //Assert
    expect(result).toEqual(expected)
})

// Author: Quintin
// Date: 2025-10-28
// Changed tests to work with new error handling

test("calculateGridComplexity, invalid range", () => {
    expect(() => calculateGridComplexity(-1, 5)).toThrow(RangeError);
});

test("calculateGridComplexity, decimal", () => {
    expect(() => calculateGridComplexity(0.3, 0)).toThrow(TypeError);
});

test("calculateGridComplexity, very very big number", () => {
    expect(calculateGridComplexity(Math.pow(2, 64), Math.pow(2, 64), Math.pow(2, 64))).toEqual(Math.pow(2, 64))
})
