'use client';

import { useMemo } from 'react';
import { cn } from '@/lib/utils';
import Svg from './Svg';

export interface PreviewShape {
	id: string;
	data: string; // Base64 encoded SVG
	rotationSpeed?: number;
	rotateClockwise?: boolean;
	useOrbit?: boolean;
}

export interface TaskGridPreviewData {
	rows: number;
	columns: number;
	solutionRow?: number;
	solutionColumn?: number;
	hexBackgroundColor: string;
	description?: string;
	shapes: PreviewShape[]; // At least 1 shape (solution), can have more
	solutionShapeId?: string; // ID of the shape to use as solution
	enableAnimation?: boolean;
}

interface TaskGridPreviewProps {
	data: TaskGridPreviewData;
	mode?: 'preview' | 'fullscreen';
	showSolution?: boolean;
	className?: string;
}

export default function TaskGridPreview({
	data,
	mode = 'preview',
	showSolution = false,
	className,
}: TaskGridPreviewProps) {
	// Find solution and default shapes
	const { solutionShape, defaultShapes } = useMemo(() => {
		const solution =
			data.shapes.find(s => s.id === data.solutionShapeId) || data.shapes[0];
		const defaults = data.shapes.filter(s => s.id !== solution?.id);

		return {
			solutionShape: solution,
			defaultShapes: defaults.length > 0 ? defaults : [solution], // Fallback if only one shape
		};
	}, [data.shapes, data.solutionShapeId]);

	// Generate grid data with random/distributed shapes
	const gridData = useMemo(() => {
		const cells: {
			row: number;
			col: number;
			shape: PreviewShape;
			isSolution: boolean;
		}[] = [];

		for (let row = 0; row < data.rows; row++) {
			for (let col = 0; col < data.columns; col++) {
				const isSolution =
					data.solutionRow !== undefined &&
					data.solutionColumn !== undefined &&
					row === data.solutionRow &&
					col === data.solutionColumn;

				// If solution cell, use solution shape
				// Otherwise, randomly select from default shapes
				const shape = isSolution
					? solutionShape
					: defaultShapes[Math.floor(Math.random() * defaultShapes.length)];

				cells.push({
					row,
					col,
					shape: shape!,
					isSolution,
				});
			}
		}

		return cells;
	}, [
		data.rows,
		data.columns,
		data.solutionRow,
		data.solutionColumn,
		solutionShape,
		defaultShapes,
	]);

	const isFullscreen = mode === 'fullscreen';

	// For preview mode, maintain consistent aspect ratio
	const previewStyles = !isFullscreen
		? {
				aspectRatio: `${data.columns} / ${data.rows}`,
				maxWidth: '100%',
				maxHeight: '200px',
				margin: '0 auto',
		  }
		: {};

	const containerClasses = cn(
		'flex flex-col',
		isFullscreen ? 'h-screen w-screen p-8' : 'w-full',
		className
	);

	const descriptionClasses = cn(
		'font-medium text-center mb-4',
		isFullscreen ? 'text-2xl md:text-3xl lg:text-4xl' : 'text-xs md:text-sm'
	);

	const gridContainerClasses = cn(
		'flex items-center justify-center',
		isFullscreen ? 'flex-1 p-4 min-h-0' : 'w-full h-full p-2'
	);

	const gridClasses = cn(
		'grid',
		isFullscreen
			? 'gap-1 md:gap-2 w-full h-full max-w-[90vw] max-h-[80vh]'
			: 'gap-0.5 w-full h-full'
	);

	const cellClasses = (isSolution: boolean) => {
		return cn(
			'flex items-center justify-center transition-all duration-200',
			'rounded-sm overflow-hidden',
			showSolution && isSolution && 'ring-4 ring-green-500'
		);
	};

	if (!solutionShape) {
		return (
			<div className='flex items-center justify-center h-32 text-sm text-muted-foreground'>
				Add at least one shape to preview
			</div>
		);
	}

	return (
		<div
			className={containerClasses}
			style={{
				backgroundColor: data.hexBackgroundColor,
				...previewStyles,
			}}>
			{/* Task Description */}
			{mode === 'fullscreen' && data.description && (
				<div className={descriptionClasses}>{data.description}</div>
			)}

			{/* Grid Container */}
			<div className={gridContainerClasses}>
				<div
					className={gridClasses}
					style={{
						gridTemplateColumns: `repeat(${data.columns}, minmax(0, 1fr))`,
						gridTemplateRows: `repeat(${data.rows}, minmax(0, 1fr))`,
					}}>
					{gridData.map((cell, index) => (
						<div
							key={`${cell.row}-${cell.col}-${index}`}
							className={cellClasses(cell.isSolution)}>
							{/* SVG Shape */}
							<Svg data={cell.shape.data} className='w-full h-full' />
						</div>
					))}
				</div>
			</div>
		</div>
	);
}
