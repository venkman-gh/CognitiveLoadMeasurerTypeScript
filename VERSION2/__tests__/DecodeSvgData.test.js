import {expect, test} from "@jest/globals";
import {decodeSvgData} from "../src/lib/utils/index.js";

test("decodeSvgData, Valid base64", () => {
    const input = 'PHN2Zz48cmVjdCB3aWR0aD0iMSIgaGVpZ2h0PSIxIi8+PC9zdmc+';
    const expected = '<svg><rect width="1" height="1"/></svg>';
    expect(decodeSvgData(input)).toBe(expected);
})

test("decodeSvgData, Invalid base64", () => {
    const input = 'this is not a base64 string :P';
    const expected = '';
    expect(decodeSvgData(input)).toBe(expected);
})

test("decodeSvgData, Not a string", () => {
    const input = 64;
    const expected = '';
    expect(decodeSvgData(input)).toBe(expected);
})

test("decodeSvgData, Already decoded", () => {
    const input = '<svg><rect width="1" height="1"/></svg>';
    const expected = '<svg><rect width="1" height="1"/></svg>';
    expect(decodeSvgData(input)).toBe(expected);
})