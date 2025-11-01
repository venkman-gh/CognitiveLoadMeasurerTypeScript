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
export const MUNZNER_RANKINGS = [{
    label: "Position on common scale",
    description: "Values are encoded using a shared linear scale (most accurate)."
}, {
    label: "Spatial Region",
    description: "Information is encoded by spatial location across regions."
}, {
    label: "Position on unaligned scale",
    description: "Values are placed along different, unaligned scales."
}, {
    label: "Color Hue",
    description: "Uses variations in hue to differentiate categories."
}, {
    label: "Length (1D)",
    description: "Encodes value using the length of a bar or line segment."
}, {
    label: "Motion",
    description: "Uses motion to attract attention or encode differences."
}, {
    label: "Tilt / Angle",
    description: "Represents values as angular orientation."
}, {
    label: "Shape",
    description: "Uses different geometric shapes to encode categories."
}, {
    label: "Area (2D size)",
    description: "Encodes value by the area of 2D shapes (less precise)."
}, {
    label: "Depth (3D position)",
    description: "Encodes using depth in 3D space; can be hard to interpret."
}, {
    label: "Color luminance",
    description: "Uses brightness to represent magnitude (medium precision)."
}, {
    label: "Color saturation",
    description: "Represents value by intensity of color (less accurate)."
}, {
    label: "Curvature",
    description: "Encodes data with curvature or bending of lines (least accurate)."
}, {
    label: "Volume (3D size)",
    description: "Uses 3D size differences to encode data (least accurate)."
}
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