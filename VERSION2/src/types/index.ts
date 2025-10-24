// Form types for creating/editing
export interface CreateResearcherForm {
  firstName: string;
  lastName: string;
}

export interface CreateExperimentForm {
  title: string;
  description: string;
  debriefingDescription: string;
  randomizeTasks: boolean;
}

export interface CreateTaskForm {
  description: string;
  hexBackgroundColor: string;
  rows: number;
  columns: number;
  munznerRanking: string;
  enableAnimation: boolean;
  rotationSpeed?: number;
  rotateClockwise?: boolean;
  selectedShapes: string[]; // ShapeImage IDs
  solutionShapeId: string;
}

export interface CreateShapeForm {
  filename: string;
  svgData: string;
}

// Munzner ranking options (based on visual encoding effectiveness)
// Ordered by effectiveness rank (lower rank = more effective)
export const MUNZNER_RANKINGS = [
  "Position on common scale",        // Rank 1
  "Spatial Region",                  // Rank 1
  "Position on unaligned scale",     // Rank 2
  "Color Hue",                       // Rank 2
  "Length (1D)",                     // Rank 3
  "Motion",                          // Rank 3
  "Tilt / Angle",                    // Rank 4
  "Shape",                           // Rank 4
  "Area (2D size)",                  // Rank 5
  "Depth (3D position)",             // Rank 6
  "Color luminance",                 // Rank 7
  "Color saturation",                // Rank 8
  "Curvature",                       // Rank 9
  "Volume (3D size)"                 // Rank 10
] as const;

export type MunznerRanking = typeof MUNZNER_RANKINGS[number];

// Grid complexity calculation helpers
export interface GridComplexity {
  rows: number;
  columns: number;
  score: number;
}

// Animation settings
export interface AnimationSettings {
  enabled: boolean;
  rotationSpeed: number;
  clockwise: boolean;
  useOrbit: boolean;
}