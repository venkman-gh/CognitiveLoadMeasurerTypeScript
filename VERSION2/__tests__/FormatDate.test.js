import { formatDate } from "../src/lib/utils";
import { expect, test } from "@jest/globals";

test("formatDate, valid", () => {
    //Arrange
    const date = new Date("2023-03-15T12:00:00Z");
    const expected = "Mar 15, 2023, 01:00 PM";

    //Act
    const result = formatDate(date);

    //Assert
    expect(result).toEqual(expected);
})

test("formatDate, no time", () => {
    const date = new Date("2023-03-15T12:00:00Z");
    const expected = "Mar 15, 2023";

    const result = formatDate(date, false);

    expect(result).toEqual(expected);
})

test("formatDate, invalid", () => {
    expect(formatDate("invalid date")).toEqual('Invalid Date')
})

test("formatDate, very very big number", () => {
    expect(formatDate(Math.pow(2, 64))).toEqual('Invalid Date')
})
