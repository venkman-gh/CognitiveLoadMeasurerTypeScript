'use client';

import { useEffect, useState } from 'react';
import { TaskFormData, TaskShape } from './types';
import TaskGrid from '@/components/shared/TaskGrid';
import { Card } from '@/components/ui/card';
import { Label } from '@/components/ui/label';
import { Button } from '@/components/ui/button';
import { Input } from '@/components/ui/input';
import { Plus, Trash2, Star, Dices, Upload, Copy, Pencil } from 'lucide-react';
import { ShapeImage } from '@/lib/database/models';
import {
	Dialog,
	DialogContent,
	DialogHeader,
	DialogTitle,
} from '@/components/ui/dialog';
import Svg from '@/components/shared/Svg';
import { cn } from '@/lib/utils';
import AddShapeDialogs from '@/app/(main_layout)/shapes/components/AddShapeDialogs';
import EditShapeDialog from './EditShapeDialog';
import { toast } from 'sonner';
import {
	Tooltip,
	TooltipContent,
	TooltipTrigger,
} from '@/components/ui/tooltip';

interface ShapesStepProps {
	formData: TaskFormData;
	updateFormData: (updates: Partial<TaskFormData>) => void;
}

export default function ShapesStep({
	formData,
	updateFormData,
}: ShapesStepProps) {
	const [availableShapes, setAvailableShapes] = useState<ShapeImage[]>([]);
	const [isShapePickerOpen, setIsShapePickerOpen] = useState(false);
	const [isLoading, setIsLoading] = useState(false);
	const [isCreateShapeOpen, setIsCreateShapeOpen] = useState(false);
	const [isImportShapeOpen, setIsImportShapeOpen] = useState(false);
	const [editingShape, setEditingShape] = useState<ShapeImage | null>(null);
	const [searchTerm, setSearchTerm] = useState('');

	useEffect(() => {
		loadShapes();
	}, []);

	const loadShapes = async () => {
		setIsLoading(true);
		try {
			const response = await fetch('/api/shapes');
			if (!response.ok) throw new Error('Failed to fetch shapes');
			const shapes = await response.json();
			setAvailableShapes(shapes);
		} catch (error) {
			console.error('Error loading shapes:', error);
		} finally {
			setIsLoading(false);
		}
	};

	const handleShapeCreated = async (newShape: ShapeImage) => {
		// Reload shapes list to include the new shape
		await loadShapes();

		// Add the newly created shape to the task
		handleAddShape(newShape);
	};

	const handleAddShape = (shape: ShapeImage) => {
		const newShape: TaskShape = {
			id: crypto.randomUUID(),
			shapeImageId: shape.id,
			fileName: shape.fileName,
			data: shape.data,
			// Initialize animation properties if animation is enabled
			...(formData.enableAnimation && {
				rotationSpeed: 10,
				rotateClockwise: true,
				useOrbit: false,
			}),
		};

		const updatedShapes = [...formData.shapes, newShape];
		const updates: Partial<TaskFormData> = { shapes: updatedShapes };

		// If this is the first shape, set it as solution
		if (formData.shapes.length === 0) {
			updates.solutionShapeId = newShape.id;
		}

		updateFormData(updates);
		setIsShapePickerOpen(false);
	};

	const handleRemoveShape = (shapeId: string) => {
		const updatedShapes = formData.shapes.filter(s => s.id !== shapeId);
		const updates: Partial<TaskFormData> = { shapes: updatedShapes };

		// If removed shape was solution, set first remaining shape as solution
		if (formData.solutionShapeId === shapeId && updatedShapes.length > 0) {
			updates.solutionShapeId = updatedShapes[0].id;
		}

		updateFormData(updates);
	};

	const handleSetSolution = (shapeId: string) => {
		updateFormData({ solutionShapeId: shapeId });
	};

	const handleRandomizeSolution = () => {
		updateFormData({
			solutionRow: Math.floor(Math.random() * formData.rows),
			solutionColumn: Math.floor(Math.random() * formData.columns),
		});
	};

	const handleDuplicateShape = async (shape: ShapeImage) => {
		try {
			// Decode the base64 data back to plain SVG text
			const svgData = atob(shape.data);

			// Create a duplicate of the shape on the server
			const response = await fetch('/api/shapes', {
				method: 'POST',
				headers: { 'Content-Type': 'application/json' },
				body: JSON.stringify({
					fileName: `${shape.fileName} (copy)`,
					data: svgData, // Send plain SVG, the API will encode it
				}),
			});

			if (!response.ok) throw new Error('Failed to duplicate shape');

			const duplicatedShape = await response.json();

			// Reload shapes list
			await loadShapes();

			toast.success(`Shape duplicated as "${duplicatedShape.fileName}"`);
		} catch (error) {
			console.error('Error duplicating shape:', error);
			toast.error('Failed to duplicate shape');
		}
	};

	const handleEditShape = (shape: ShapeImage) => {
		// Open the edit dialog for this shape
		setEditingShape(shape);
	};

	const handleShapeUpdated = async () => {
		// Reload the shapes list
		await loadShapes();
		// Close the edit dialog
		setEditingShape(null);
	};

	const handleFocus = (e: React.FocusEvent<HTMLInputElement>) => {
		e.target.select();
	};

	// Filter shapes based on search term
	const filteredShapes = availableShapes.filter(shape =>
		shape.fileName.toLowerCase().includes(searchTerm.toLowerCase())
	);

	// Build a minimal Task object for preview
	const taskPreview = {
		id: 'preview',
		nr: 'preview',
		description: formData.description,
		hexBackgroundColor: formData.hexBackgroundColor,
		rows: formData.rows,
		columns: formData.columns,
		solutionRow: formData.solutionRow ?? 0,
		solutionColumn: formData.solutionColumn ?? 0,
		gridComplexityBaselineSize: 100,
		munznerRankingCsv: '',
		solutionShapeImageId: formData.solutionShapeId ?? '',
		enableAnimation: formData.enableAnimation ? 1 : 0,
		complexityScore: 0,
		createdAt: '',
		updateAt: '',
		shapes: formData.shapes.map(s => ({
			id: s.id,
			fileName: s.fileName || '',
			fileExtension: 'svg',
			data: s.data,
			createdAt: '',
			updateAt: '',
			rotationSpeed: s.rotationSpeed ?? 0,
			rotateClockwise: s.rotateClockwise ? 1 : 0,
			useOrbit: s.useOrbit ? 1 : 0,
		})),
	};

	return (
		<div className='grid grid-cols-2 gap-6'>
			{/* Left: Shape Selection */}
			<div className='space-y-4'>
				{/* Solution Position */}
				<div>
					<div className='flex items-center justify-between'>
						<Label>
							Solution Position <span className='text-red-500'>*</span>
						</Label>
						<Button
							type='button'
							variant='outline'
							size='sm'
							onClick={handleRandomizeSolution}
							className='h-8 gap-2'>
							<Dices className='w-4 h-4' />
							Randomize
						</Button>
					</div>
					<p className='text-xs text-muted-foreground mb-2'>
						The solution shape will appear at this grid position
					</p>
					<div className='grid grid-cols-2 gap-4'>
						<div>
							<Label htmlFor='solutionRow' className='text-xs'>
								Row (1-{formData.rows})
							</Label>
							<Input
								id='solutionRow'
								type='number'
								min={1}
								max={formData.rows}
								value={(formData.solutionRow ?? 0) + 1}
								onFocus={handleFocus}
								onChange={e =>
									updateFormData({
										solutionRow: Math.max(
											0,
											Math.min(
												formData.rows - 1,
												(parseInt(e.target.value) || 1) - 1
											)
										),
									})
								}
							/>
						</div>
						<div>
							<Label htmlFor='solutionColumn' className='text-xs'>
								Column (1-{formData.columns})
							</Label>
							<Input
								id='solutionColumn'
								type='number'
								min={1}
								max={formData.columns}
								value={(formData.solutionColumn ?? 0) + 1}
								onFocus={handleFocus}
								onChange={e =>
									updateFormData({
										solutionColumn: Math.max(
											0,
											Math.min(
												formData.columns - 1,
												(parseInt(e.target.value) || 1) - 1
											)
										),
									})
								}
							/>
						</div>
					</div>
				</div>

				<div>
					<Label>
						Selected Shapes <span className='text-red-500'>*</span>
					</Label>
					<p className='text-xs text-muted-foreground mb-2'>
						Add at least 2 shapes. The solution shape will appear in the
						designated cell.
					</p>
					{/* Table-like header */}
					<div className='grid grid-cols-[80px_1fr_80px_80px] gap-2 px-2 py-1 text-xs font-medium text-muted-foreground border-b'>
						<div>Preview</div>
						<div>Name</div>
						<div className='text-center'>Solution</div>
						<div className='text-center'>Remove</div>
					</div>{' '}
					{/* Table-like rows */}
					<div className='space-y-1 max-h-80 overflow-y-auto'>
						{formData.shapes.map(shape => (
							<div
								key={shape.id}
								className={cn(
									'grid grid-cols-[80px_1fr_80px_80px] gap-2 items-center p-2 rounded border hover:bg-gray-50 transition-colors',
									formData.solutionShapeId === shape.id &&
										'bg-yellow-50 border-yellow-500'
								)}>
								{/* Preview */}
								<div className='flex justify-center'>
									<div className='w-14 h-14 border rounded bg-white flex items-center justify-center'>
										<Svg data={shape.data} className='w-12 h-12' />
									</div>
								</div>

								{/* Name */}
								<div className='min-w-0'>
									<p className='text-sm font-medium truncate'>
										{shape.fileName}
									</p>
									{formData.solutionShapeId === shape.id && (
										<p className='text-xs text-yellow-700 flex items-center gap-1'>
											<Star className='w-3 h-3 fill-yellow-500' />
											Solution Shape
										</p>
									)}
								</div>

								{/* Solution Button */}
								<div className='flex justify-center'>
									<Button
										size='sm'
										variant='ghost'
										onClick={() => handleSetSolution(shape.id)}
										disabled={formData.solutionShapeId === shape.id}
										title='Set as solution'
										className='h-8 w-8 p-0'>
										<Star
											className={cn(
												'w-4 h-4',
												formData.solutionShapeId === shape.id &&
													'fill-yellow-500 text-yellow-500'
											)}
										/>
									</Button>
								</div>

								{/* Remove Button */}
								<div className='flex justify-center'>
									<Button
										size='sm'
										variant='ghost'
										onClick={() => handleRemoveShape(shape.id)}
										title='Remove from task'
										className='text-red-600 hover:text-red-700 hover:bg-red-50 h-8 w-8 p-0'>
										<Trash2 className='w-4 h-4' />
									</Button>
								</div>
							</div>
						))}
					</div>
					<Button
						onClick={() => setIsShapePickerOpen(true)}
						variant='outline'
						className='w-full mt-2'>
						<Plus className='w-4 h-4 mr-2' />
						Add Shape
					</Button>
				</div>
			</div>

			{/* Right: Live Preview */}
			<div>
				<Label>Live Preview</Label>
				<Card className='mt-2 p-4 bg-gray-50'>
					<TaskGrid task={taskPreview} mode='preview' />
				</Card>
				<p className='text-xs text-muted-foreground mt-2'>
					{formData.shapes.length} shape(s) added
					{formData.shapes.length >= 2
						? ' ✓'
						: ` (need ${2 - formData.shapes.length} more)`}
					<br />
					Solution: Row {(formData.solutionRow ?? 0) + 1}, Column{' '}
					{(formData.solutionColumn ?? 0) + 1}
				</p>
			</div>

			{/* Shape Picker Dialog */}
			<Dialog
				open={isShapePickerOpen}
				onOpenChange={open => {
					setIsShapePickerOpen(open);
					if (!open) setSearchTerm(''); // Clear search when closing
				}}>
				<DialogContent size='md'>
					<DialogHeader>
						<DialogTitle>Select a Shape</DialogTitle>
					</DialogHeader>

					{/* Search input */}
					<div className='pb-3'>
						<Input
							placeholder='Search shapes...'
							value={searchTerm}
							onChange={e => setSearchTerm(e.target.value)}
							className='w-full'
						/>
					</div>

					{/* Quick create/import buttons */}
					<div className='grid grid-cols-2 gap-2 pb-4 border-b'>
						<Button
							variant='outline'
							className='w-full'
							onClick={() => setIsCreateShapeOpen(true)}>
							<Plus className='w-4 h-4 mr-2' />
							Create New Shape
						</Button>
						<Button
							variant='outline'
							className='w-full'
							onClick={() => setIsImportShapeOpen(true)}>
							<Upload className='w-4 h-4 mr-2' />
							Import Shape
						</Button>
					</div>

					<div className='grid grid-cols-3 gap-3 max-h-96 overflow-y-auto'>
						{isLoading ? (
							<p className='col-span-3 text-center text-muted-foreground py-8'>
								Loading shapes...
							</p>
						) : filteredShapes.length === 0 ? (
							<p className='col-span-3 text-center text-muted-foreground py-8'>
								{searchTerm
									? `No shapes found matching "${searchTerm}"`
									: 'No shapes available'}
							</p>
						) : (
							filteredShapes.map(shape => {
								// Check if this shape is already added to the task
								const isAlreadyAdded = formData.shapes.some(
									s => s.shapeImageId === shape.id
								);

								return (
									<div
										key={shape.id}
										className={cn(
											'p-3 border rounded transition-colors flex flex-col items-center gap-2 relative group',
											isAlreadyAdded
												? 'bg-gray-100 border-gray-300 cursor-not-allowed'
												: 'hover:border-yellow-500 hover:bg-yellow-50'
										)}>
										{/* Shape preview - clickable to add */}
										<button
											onClick={() => !isAlreadyAdded && handleAddShape(shape)}
											disabled={isAlreadyAdded}
											className={cn(
												'w-full flex flex-col items-center gap-2',
												isAlreadyAdded && 'cursor-not-allowed opacity-50'
											)}>
											<div className='w-16 h-16 flex items-center justify-center'>
												<Svg data={shape.data} className='w-full h-full' />
											</div>
											<p className='text-xs text-center truncate w-full'>
												{shape.fileName}
											</p>
											{isAlreadyAdded && (
												<span className='text-xs text-gray-500 font-medium'>
													Already added
												</span>
											)}
										</button>

										{/* Action buttons - shown on hover */}
										<div className='flex gap-1 mt-1 opacity-0 group-hover:opacity-100 transition-opacity'>
											<Tooltip>
												<TooltipTrigger asChild>
													<Button
														size='sm'
														variant='ghost'
														onClick={e => {
															e.stopPropagation();
															handleEditShape(shape);
														}}
														className='h-7 w-7 p-0 text-blue-600 hover:text-blue-700 hover:bg-blue-50'>
														<Pencil className='w-3 h-3' />
													</Button>
												</TooltipTrigger>
												<TooltipContent>Edit shape</TooltipContent>
											</Tooltip>

											<Tooltip>
												<TooltipTrigger asChild>
													<Button
														size='sm'
														variant='ghost'
														onClick={e => {
															e.stopPropagation();
															handleDuplicateShape(shape);
														}}
														className='h-7 w-7 p-0 text-green-600 hover:text-green-700 hover:bg-green-50'>
														<Copy className='w-3 h-3' />
													</Button>
												</TooltipTrigger>
												<TooltipContent>Duplicate shape</TooltipContent>
											</Tooltip>
										</div>
									</div>
								);
							})
						)}
					</div>
				</DialogContent>
			</Dialog>

			{/* Shape creation/import dialogs */}
			<AddShapeDialogs
				onShapeAdded={handleShapeCreated}
				openCreate={isCreateShapeOpen}
				onOpenCreateChange={setIsCreateShapeOpen}
				openImport={isImportShapeOpen}
				onOpenImportChange={setIsImportShapeOpen}
				hideTriggers={true}
			/>

			{/* Shape edit dialog */}
			<EditShapeDialog
				shape={editingShape}
				open={!!editingShape}
				onOpenChange={open => {
					if (!open) setEditingShape(null);
				}}
				onShapeUpdated={handleShapeUpdated}
			/>
		</div>
	);
}
