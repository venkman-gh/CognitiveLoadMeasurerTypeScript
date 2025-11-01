import {expect, test} from "@jest/globals";
import {encodeSvgData} from "../src/lib/utils/index.js";

test("encodeSvgData, Valid svg", () => {
    const sampleSvg = '<svg><rect width="1" height="1"/></svg>';
    const expected = 'PHN2Zz48cmVjdCB3aWR0aD0iMSIgaGVpZ2h0PSIxIi8+PC9zdmc+';
    expect(encodeSvgData(sampleSvg)).toBe(expected);
})

test("encodeSvgData, Empty string", () => {
    const sampleSvg = '';
    const expected = '';
    expect(encodeSvgData(sampleSvg)).toBe(expected);
})


