'use client';

import { useMemo, useState, memo } from 'react';
import { cn, getRotationStyle } from '@/lib/utils';
import Svg from './Svg';
import { ShapeImage, Task } from '@/lib/database/models';

// Memoize individual grid cell to prevent unnecessary re-renders
const GridCell = memo(function GridCell({
	cell,
	index,
	animated,
	interactive,
	isClicked,
	showSolution,
	onClick,
}: {
	cell: {
		row: number;
		col: number;
		shape: ShapeImage;
		isSolution: boolean;
		initialRotation: number;
	};
	index: number;
	animated: boolean;
	interactive: boolean;
	isClicked: boolean;
	showSolution: boolean;
	onClick: () => void;
}) {
	// Get animation properties from the shape (only if animated is enabled)
	const rotationSpeed = animated ? cell.shape.rotationSpeed ?? 0 : 0;
	const rotateClockwise = animated ? cell.shape.rotateClockwise === 1 : true;
	const useOrbit = animated ? cell.shape.useOrbit === 1 : false;

	// Calculate animation delay based on initial rotation
	const hasAnimationData =
		cell.shape.rotationSpeed !== undefined && cell.shape.rotationSpeed > 0;

	const animationDelay =
		animated && hasAnimationData && rotationSpeed > 0
			? `-${(cell.initialRotation / 360) * (360 / rotationSpeed)}s`
			: undefined;

	const animationStyle = getRotationStyle(
		rotationSpeed,
		rotateClockwise,
		useOrbit
	);

	const cellClasses = cn(
		'flex items-center justify-center transition-all duration-200',
		'rounded-sm',
		interactive && 'cursor-pointer hover:scale-105 hover:shadow-lg',
		isClicked && 'ring-4 ring-blue-500 scale-105',
		showSolution && cell.isSolution && 'ring-4 ring-green-500'
	);

	return (
		<div
			key={`${cell.row}-${cell.col}-${index}`}
			className={cellClasses}
			onClick={onClick}
			role={interactive ? 'button' : undefined}
			tabIndex={interactive ? 0 : undefined}
			aria-label={
				interactive
					? `Cell at row ${cell.row + 1}, column ${cell.col + 1}`
					: undefined
			}>
			{/* SVG Shape with optional animation/orbit */}
			{useOrbit ? (
				<div
					style={{
						animation: animationStyle,
						animationDelay,
						willChange: animated ? 'transform' : 'auto',
					}}
					className='w-full h-full flex items-center justify-center'>
					<div className='w-3/4 h-3/4 flex items-center justify-center'>
						<Svg data={cell.shape.data} className='w-full h-full' />
					</div>
				</div>
			) : (
				<div
					className='w-full h-full relative flex items-center justify-center'
					style={{
						animation: animationStyle,
						animationDelay,
						willChange: animated ? 'transform' : 'auto',
					}}>
					<div className='w-3/4 h-3/4 flex items-center justify-center'>
						<Svg data={cell.shape.data} className='w-full h-full' />
					</div>
				</div>
			)}
		</div>
	);
});

interface TaskGridProps {
	// Task configuration
	task: Task;

	// Display modes
	mode?: 'preview' | 'fullscreen';

	// Optional: Enable interaction (for actual experiment)
	interactive?: boolean;
	animated?: boolean;

	// Optional: Cell click handler (row, col, isCorrect)
	onCellClick?: (row: number, col: number, isCorrect: boolean) => void;

	// Optional: Show solution indicator
	showSolution?: boolean;

	// Optional: Custom className
	className?: string;
}

export default function TaskGrid({
	task,
	mode = 'preview',
	interactive = false,
	animated = false,
	onCellClick,
	showSolution = false,
	className,
}: TaskGridProps) {
	const [clickedCell, setClickedCell] = useState<{
		row: number;
		col: number;
	} | null>(null);

	// Generate grid data
	const gridData = useMemo(() => {
		// Return empty array if no shapes available
		if (!task.shapes || task.shapes.length === 0) {
			return [];
		}

		const cells: {
			row: number;
			col: number;
			shape: ShapeImage;
			isSolution: boolean;
			initialRotation: number; // Random starting rotation
		}[] = [];

		// Find solution shape from the shapes array
		const solutionShape = task.shapes?.find(
			s => s.id === task.solutionShapeImageId
		);

		// Get non-solution shapes for random selection
		const nonSolutionShapes =
			task.shapes?.filter(s => s.id !== task.solutionShapeImageId) || [];

		for (let row = 0; row < task.rows; row++) {
			for (let col = 0; col < task.columns; col++) {
				const isSolution =
					row === task.solutionRow && col === task.solutionColumn;

				let shapeImage: ShapeImage;

				if (isSolution) {
					// For the solution cell, use the shape matching solutionShapeImageId
					shapeImage = solutionShape || task.shapes[0];
				} else {
					// For other cells, pick a random shape excluding the solution
					if (nonSolutionShapes.length > 0) {
						const randomShape =
							nonSolutionShapes[
								Math.floor(Math.random() * nonSolutionShapes.length)
							];
						shapeImage = randomShape;
					} else {
						// Fallback: use any available shape
						shapeImage = task.shapes[0];
					}
				}

				cells.push({
					row,
					col,
					shape: shapeImage,
					isSolution,
					initialRotation: Math.random() * 360, // Random angle between 0-360
				});
			}
		}

		return cells;
	}, [task]);

	const handleCellClick = (row: number, col: number, isSolution: boolean) => {
		if (!interactive) return;

		setClickedCell({ row, col });
		onCellClick?.(row, col, isSolution);
	};

	// Responsive sizing based on mode
	const isFullscreen = mode === 'fullscreen';

	// For preview mode, maintain consistent aspect ratio
	const previewStyles = !isFullscreen
		? {
				aspectRatio: `${task.columns} / ${task.rows}`,
				maxWidth: '100%',
				maxHeight: '400px',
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

	// Calculate cell size to fit the container
	const gridClasses = cn(
		'grid',
		isFullscreen
			? 'gap-1 md:gap-2 w-full h-full max-w-[90vw] max-h-[80vh]'
			: 'gap-0.5 w-full h-full'
	);

	return (
		<div
			className={containerClasses}
			style={{
				backgroundColor: task.hexBackgroundColor,
				...previewStyles,
			}}>
			{/* Task Description */}
			{mode == 'fullscreen' && (
				<div className={descriptionClasses}>{task.description}</div>
			)}

			{/* Grid Container */}
			<div className={gridContainerClasses}>
				{gridData.length === 0 ? (
					<div className='flex items-center justify-center text-sm text-muted-foreground'>
						No shapes configured
					</div>
				) : (
					<div
						className={gridClasses}
						style={{
							gridTemplateColumns: `repeat(${task.columns}, minmax(0, 1fr))`,
							gridTemplateRows: `repeat(${task.rows}, minmax(0, 1fr))`,
						}}>
						{gridData.map((cell, index) => (
							<GridCell
								key={`${cell.row}-${cell.col}-${index}`}
								cell={cell}
								index={index}
								animated={animated}
								interactive={interactive}
								isClicked={
									clickedCell?.row === cell.row && clickedCell?.col === cell.col
								}
								showSolution={showSolution}
								onClick={() =>
									handleCellClick(cell.row, cell.col, cell.isSolution)
								}
							/>
						))}
					</div>
				)}
			</div>

			{/* Optional footer for fullscreen mode */}
			{isFullscreen && interactive && (
				<div className='text-center text-sm md:text-base text-white/80 pb-4'>
					Click on the shape that is different
				</div>
			)}
		</div>
	);
}
