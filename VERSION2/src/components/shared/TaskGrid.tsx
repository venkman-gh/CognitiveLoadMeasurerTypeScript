'use client';

import { useMemo, useState } from 'react';
import { cn } from '@/lib/utils';
import Svg from './Svg';
import { ShapeImage, TaskWithShapes } from '@/lib/database/models';

interface TaskGridProps {
	// Task configuration
	task: TaskWithShapes;

	// Display modes
	mode?: 'preview' | 'fullscreen';

	// Optional: Enable interaction (for actual experiment)
	interactive?: boolean;
	onCellClick?: (row: number, col: number, isCorrect: boolean) => void;

	// Optional: Show solution indicator
	showSolution?: boolean;

	// Optional: Custom className
	className?: string;
}

// TODO: Animate toggle
export default function TaskGrid({
	task,
	mode = 'preview',
	interactive = false,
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
		const cells: {
			row: number;
			col: number;
			shape: ShapeImage;
			isSolution: boolean;
		}[] = [];

		for (let row = 0; row < task.rows; row++) {
			for (let col = 0; col < task.columns; col++) {
				const isSolution =
					row === task.solutionRow && col === task.solutionColumn;
				cells.push({
					row,
					col,
					shape: isSolution ? task.solutionShape : task.defaultShape,
					isSolution,
				});
			}
		}

		return cells;
	}, [
		task.rows,
		task.columns,
		task.solutionRow,
		task.solutionColumn,
		task.defaultShape,
		task.solutionShape,
	]);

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

	// Calculate cell size to fit the container
	const gridClasses = cn(
		'grid',
		isFullscreen
			? 'gap-1 md:gap-2 w-full h-full max-w-[90vw] max-h-[80vh]'
			: 'gap-0.5 w-full h-full'
	);

	const cellClasses = (isSolution: boolean, row: number, col: number) => {
		const isClicked = clickedCell?.row === row && clickedCell?.col === col;

		return cn(
			'flex items-center justify-center transition-all duration-200',
			'rounded-sm overflow-hidden',
			interactive && 'cursor-pointer hover:scale-105 hover:shadow-lg',
			isClicked && 'ring-4 ring-blue-500 scale-105',
			showSolution && isSolution && 'ring-4 ring-green-500'
		);
	};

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
				<div
					className={gridClasses}
					style={{
						gridTemplateColumns: `repeat(${task.columns}, minmax(0, 1fr))`,
						gridTemplateRows: `repeat(${task.rows}, minmax(0, 1fr))`,
					}}>
					{gridData.map((cell, index) => (
						<div
							key={`${cell.row}-${cell.col}-${index}`}
							className={cellClasses(cell.isSolution, cell.row, cell.col)}
							onClick={() =>
								handleCellClick(cell.row, cell.col, cell.isSolution)
							}
							role={interactive ? 'button' : undefined}
							tabIndex={interactive ? 0 : undefined}
							aria-label={
								interactive
									? `Cell at row ${cell.row + 1}, column ${cell.col + 1}`
									: undefined
							}>
							{/* SVG Shape */}
							<Svg data={cell.shape.data} className='w-full h-full' />
						</div>
					))}
				</div>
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
