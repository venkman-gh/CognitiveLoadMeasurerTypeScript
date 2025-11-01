// jest.config.js
const nextJest = require('next/jest')

const createJestConfig = nextJest({
    dir: './',
})

const customJestConfig = {
    testEnvironment: 'jsdom',
    collectCoverageFrom: [
        "src/**/*.{js,ts,jsx,tsx}",
        "!src/**/*.d.ts"
    ],
}

module.exports = createJestConfig(customJestConfig)