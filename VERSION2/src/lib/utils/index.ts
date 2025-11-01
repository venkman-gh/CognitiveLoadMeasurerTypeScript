import { clsx, type ClassValue } from "clsx"
import { twMerge } from "tailwind-merge"
import { MunznerRanking, MUNZNER_RANKINGS } from '@/types';

export function cn(...inputs: ClassValue[]) {
  return twMerge(clsx(inputs))
}

/**
 * Calculate grid complexity score based on rows and columns
 * Formula: (rows * columns) / baselineSize
 */

// Author: Britt
// Date: 2025-10-27
// Added constraints for negative numbers and decimals based on unit tests in CalculateGridComplexity.test.js
// old code:
//     export function calculateGridComplexity(rows: number, columns: number, baselineSize: number = 100): number {
//       return Number(((rows * columns) / baselineSize).toFixed(1));

// Author: Quintin
// Date: 2025-10-28
// Changed error handling to throw proper errors instead of returning a string.

export function calculateGridComplexity(rows: number, columns: number, baselineSize: number = 100): number {
  if (!Number.isInteger(rows) || !Number.isInteger(columns) || !Number.isInteger(baselineSize)) {
    throw new TypeError("Inputs must be integers");
  }
  if (rows < 0 || columns < 0 || baselineSize <= 0) {
    throw new RangeError("Inputs must be positive");
  }
  return Number(((rows * columns) / baselineSize).toFixed(1));
}
/**
 * Generate random solution position within grid bounds
 */

// Author: Britt
// Date: 2025-10-27
// Added constraints for negative numbers and decimals based on unit tests in GenerateRandomSolution.test.js
// old code:
//     export function generateRandomSolution(rows: number, columns: number): { row: number; column: number } {
//     return {
//        row: Math.floor(Math.random() * rows),
//        column: Math.floor(Math.random() * columns)}

// Author: Quintin
// Date: 2025-10-28
// Changed error handling to throw proper errors instead of returning a string.

export function generateRandomSolution(rows: number, columns: number): { row: number; column: number } {
  if (!Number.isInteger(rows) || !Number.isInteger(columns)) {
    throw new TypeError("Inputs must be integers");
  }
  if (rows <= 0 || columns <= 0) {
    throw new RangeError("Inputs must be positive");
  }
  return {
    row: Math.floor(Math.random() * rows),
    column: Math.floor(Math.random() * columns)
  };
}

/**
 * Decode SVG data to readable SVG string
 * Handles base64 strings and already decoded SVG strings
 */
export function decodeSvgData(data: string): string {
  try {
    if (typeof data === 'string') {
      // If it's already decoded SVG, return as is
      if (data.startsWith('<svg') || data.startsWith('<?xml')) {
        return data;
      }
      // Try to decode as base64
      return atob(data);
    }
    return '';
  } catch (error) {
    console.error('Failed to decode SVG data:', error);
    return '';
  }
}

/**
 * Encode SVG string to base64
 */
export function encodeSvgData(svgString: string): string {
  try {
    return btoa(svgString);
  } catch (error) {
    console.error('Failed to encode SVG data:', error);
    return '';
  }
}

/**
 * Validate SVG content
 */
export function isValidSvg(svgString: string): boolean {
  // Check if we're in a browser environment
  if (typeof window !== 'undefined' && typeof DOMParser !== 'undefined') {
    try {
      const parser = new DOMParser();
      const doc = parser.parseFromString(svgString, 'image/svg+xml');
      const errorNode = doc.querySelector('parsererror');
      return !errorNode && doc.documentElement.tagName.toLowerCase() === 'svg';
    } catch (_error) {
      console.warn('DOMParser validation failed:', _error);
      return isValidSvgFallback(svgString);
    }
  }

  // Fallback for server-side or when DOMParser is not available
  return isValidSvgFallback(svgString);
}

/**
 * Fallback SVG validation using regex pattern matching
 */
// Author: Tygo
// Date: 2025-10-28
// Exported function for testing
// old code:
// function isValidSvgFallback(svgString: string): boolean {
export function isValidSvgFallback(svgString: string): boolean {
  if (!svgString || typeof svgString !== 'string') {
    return false;
  }

  // Remove whitespace and convert to lowercase for easier matching
  const trimmed = svgString.trim();

  // Check for basic SVG structure
  const svgRegex = /^<svg[\s\S]*<\/svg>$/i;
  const xmlSvgRegex = /^<\?xml[\s\S]*<svg[\s\S]*<\/svg>$/i;

  return svgRegex.test(trimmed) || xmlSvgRegex.test(trimmed);
}

/**
 * Format date for display
 */
export function formatDate(dateString: string, includeTime: boolean = true): string {
  try {
    const date = new Date(dateString);
    const options: Intl.DateTimeFormatOptions = {
      year: 'numeric',
      month: 'short',
      day: 'numeric'
    };

    if (includeTime) {
      options.hour = '2-digit';
      options.minute = '2-digit';
    }

    return date.toLocaleDateString('en-US', options);
  } catch {
    // Author: Rick
    // Date: 2025-10-28
    // Changed return value from original 'dateString' to 'Invalid Date' to match unit test FormatDate.test.js
    // return dateString;
    return "Invalid Date";
  }
}

/**
 * Animation utilities
 */
export function getRotationStyle(
  rotationSpeed: number,
  clockwise: boolean,
  useOrbit: boolean = false
): string {
  const direction = clockwise ? 'normal' : 'reverse';
  const duration = rotationSpeed > 0 ? 360 / rotationSpeed : 0; // Convert to seconds

  const animationName = useOrbit ? 'orbit' : 'spin';
  return `${animationName} ${duration}s linear infinite ${direction}`;
}
