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
export function calculateGridComplexity(rows: number, columns: number, baselineSize: number = 100): number {
  return Number(((rows * columns) / baselineSize).toFixed(1));
}

/**
 * Generate random solution position within grid bounds
 */
export function generateRandomSolution(rows: number, columns: number): { row: number; column: number } {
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
function isValidSvgFallback(svgString: string): boolean {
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
 * Get Munzner ranking color for visual distinction
 */
export function getMunznerRankingColor(ranking: MunznerRanking): string {
  const index = MUNZNER_RANKINGS.indexOf(ranking);
  const colors = [
    '#ef4444', // red
    '#f97316', // orange  
    '#eab308', // yellow
    '#22c55e', // green
    '#06b6d4', // cyan
    '#3b82f6', // blue
    '#8b5cf6', // violet
    '#ec4899', // pink
    '#f59e0b', // amber
    '#10b981', // emerald
    '#6366f1', // indigo
    '#84cc16', // lime
    '#f43f5e'  // rose
  ];
  return colors[index % colors.length];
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
    return dateString;
  }
}

/**
 * Generate unique ID (for POC - in real app would use proper UUID library)
 */
export function generateId(): string {
  return 'xxxxxxxx-xxxx-4xxx-yxxx-xxxxxxxxxxxx'.replace(/[xy]/g, function (c) {
    const r = Math.random() * 16 | 0;
    const v = c == 'x' ? r : (r & 0x3 | 0x8);
    return v.toString(16);
  });
}

/**
 * Color utilities for hex color validation and manipulation
 */
export function isValidHexColor(hex: string): boolean {
  return /^#([A-Fa-f0-9]{6}|[A-Fa-f0-9]{3})$/.test(hex);
}

export function getContrastColor(hexColor: string): string {
  // Convert hex to RGB
  const r = parseInt(hexColor.substr(1, 2), 16);
  const g = parseInt(hexColor.substr(3, 2), 16);
  const b = parseInt(hexColor.substr(5, 2), 16);

  // Calculate luminance
  const luminance = (0.299 * r + 0.587 * g + 0.114 * b) / 255;

  // Return black or white based on luminance
  return luminance > 0.5 ? '#000000' : '#ffffff';
}

/**
 * Grid layout utilities
 */
export function calculateCellSize(containerWidth: number, containerHeight: number, rows: number, columns: number): { width: number; height: number } {
  const cellWidth = Math.floor(containerWidth / columns);
  const cellHeight = Math.floor(containerHeight / rows);

  // Make cells square by using the smaller dimension
  const size = Math.min(cellWidth, cellHeight);

  return { width: size, height: size };
}

/**
 * Animation utilities
 */
export function getRotationStyle(rotationSpeed: number, clockwise: boolean): string {
  const direction = clockwise ? 'normal' : 'reverse';
  const duration = rotationSpeed > 0 ? 60 / rotationSpeed : 0; // Convert to seconds

  return `spin ${duration}s linear infinite ${direction}`;
}
