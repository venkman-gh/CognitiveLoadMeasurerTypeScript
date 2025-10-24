'use client';

import { useEffect, useState } from 'react';
import { TaskFormData, TaskShape } from './types';
import TaskGridPreview from '@/components/shared/TaskGridPreview';
import { Card } from '@/components/ui/card';
import { Label } from '@/components/ui/label';
import { Button } from '@/components/ui/button';
import { Plus, Trash2, Star } from 'lucide-react';
import { ShapeImage } from '@/lib/database/models';
import {
	Dialog,
	DialogContent,
	DialogHeader,
	DialogTitle,
} from '@/components/ui/dialog';
import Svg from '@/components/shared/Svg';
import { cn } from '@/lib/utils';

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

	const handleAddShape = (shape: ShapeImage) => {
		const newShape: TaskShape = {
			id: crypto.randomUUID(),
			shapeImageId: shape.id,
			fileName: shape.fileName,
			data: shape.data,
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

	// Prepare preview data
	const previewData = {
		rows: formData.rows,
		columns: formData.columns,
		solutionRow: formData.solutionRow,
		solutionColumn: formData.solutionColumn,
		hexBackgroundColor: formData.hexBackgroundColor,
		description: formData.description,
		shapes: formData.shapes.map(s => ({
			id: s.id,
			data: s.data,
		})),
		solutionShapeId: formData.solutionShapeId,
	};

	return (
		<div className='grid grid-cols-2 gap-6'>
			{/* Left: Shape Selection */}
			<div className='space-y-4'>
				<div>
					<Label>
						Selected Shapes <span className='text-red-500'>*</span>
					</Label>
					<p className='text-xs text-muted-foreground mb-2'>
						Add at least 2 shapes. The solution shape will appear in the
						designated cell.
					</p>

					<div className='space-y-2 max-h-96 overflow-y-auto'>
						{formData.shapes.map(shape => (
							<Card
								key={shape.id}
								className={cn(
									'p-3 flex items-center gap-3',
									formData.solutionShapeId === shape.id &&
										'ring-2 ring-yellow-500'
								)}>
								<div className='w-12 h-12 border rounded bg-white flex items-center justify-center'>
									<Svg data={shape.data} className='w-10 h-10' />
								</div>
								<div className='flex-1'>
									<p className='text-sm font-medium'>{shape.fileName}</p>
									{formData.solutionShapeId === shape.id && (
										<p className='text-xs text-yellow-700 flex items-center gap-1'>
											<Star className='w-3 h-3 fill-yellow-500' />
											Solution Shape
										</p>
									)}
								</div>
								<div className='flex gap-1'>
									{formData.solutionShapeId !== shape.id && (
										<Button
											size='sm'
											variant='ghost'
											onClick={() => handleSetSolution(shape.id)}
											title='Set as solution'>
											<Star className='w-4 h-4' />
										</Button>
									)}
									<Button
										size='sm'
										variant='ghost'
										onClick={() => handleRemoveShape(shape.id)}
										className='text-red-600 hover:text-red-700'>
										<Trash2 className='w-4 h-4' />
									</Button>
								</div>
							</Card>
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
					<TaskGridPreview data={previewData} mode='preview' />
				</Card>
				<p className='text-xs text-muted-foreground mt-2'>
					{formData.shapes.length} shape(s) added
					{formData.shapes.length >= 2
						? ' ✓'
						: ` (need ${2 - formData.shapes.length} more)`}
				</p>
			</div>

			{/* Shape Picker Dialog */}
			<Dialog open={isShapePickerOpen} onOpenChange={setIsShapePickerOpen}>
				<DialogContent size='md'>
					<DialogHeader>
						<DialogTitle>Select a Shape</DialogTitle>
					</DialogHeader>

					<div className='grid grid-cols-3 gap-3 max-h-96 overflow-y-auto'>
						{isLoading ? (
							<p className='col-span-3 text-center text-muted-foreground py-8'>
								Loading shapes...
							</p>
						) : availableShapes.length === 0 ? (
							<p className='col-span-3 text-center text-muted-foreground py-8'>
								No shapes available
							</p>
						) : (
							availableShapes.map(shape => (
								<button
									key={shape.id}
									onClick={() => handleAddShape(shape)}
									className='p-3 border rounded hover:border-yellow-500 hover:bg-yellow-50 transition-colors flex flex-col items-center gap-2'>
									<div className='w-16 h-16 flex items-center justify-center'>
										<Svg data={shape.data} className='w-full h-full' />
									</div>
									<p className='text-xs text-center truncate w-full'>
										{shape.fileName}
									</p>
								</button>
							))
						)}
					</div>
				</DialogContent>
			</Dialog>
		</div>
	);
}
