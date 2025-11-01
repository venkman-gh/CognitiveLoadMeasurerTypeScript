'use client';

import { useEffect } from 'react';
import { TaskFormData } from './types';
import TaskGrid from '@/components/shared/TaskGrid';
import { Card } from '@/components/ui/card';
import { Label } from '@/components/ui/label';
import { Input } from '@/components/ui/input';
import { Checkbox } from '@/components/ui/checkbox';
import {
	Select,
	SelectContent,
	SelectItem,
	SelectTrigger,
	SelectValue,
} from '@/components/ui/select';
import Svg from '@/components/shared/Svg';

interface AnimationStepProps {
	formData: TaskFormData;
	updateFormData: (updates: Partial<TaskFormData>) => void;
}

export default function AnimationStep({
	formData,
	updateFormData,
}: AnimationStepProps) {
	// Ensure all shapes have animation properties if animation is enabled
	useEffect(() => {
		if (formData.enableAnimation) {
			const needsUpdate = formData.shapes.some(
				shape =>
					shape.rotationSpeed === undefined ||
					shape.rotateClockwise === undefined ||
					shape.useOrbit === undefined
			);

			if (needsUpdate) {
				const updatedShapes = formData.shapes.map(shape => ({
					...shape,
					rotationSpeed: shape.rotationSpeed ?? 90,
					rotateClockwise: shape.rotateClockwise ?? true,
					useOrbit: shape.useOrbit ?? false,
				}));
				updateFormData({ shapes: updatedShapes });
			}
		}
	}, [formData.enableAnimation, formData.shapes, updateFormData]);

	const handleEnableAnimationChange = (checked: boolean) => {
		updateFormData({ enableAnimation: checked });

		if (checked) {
			// If enabling animation, initialize default values for all shapes
			const updatedShapes = formData.shapes.map(shape => ({
				...shape,
				rotationSpeed: shape.rotationSpeed ?? 10,
				rotateClockwise: shape.rotateClockwise ?? true,
				useOrbit: shape.useOrbit ?? false,
			}));
			updateFormData({ shapes: updatedShapes });
		} else {
			// If disabling animation, remove animation properties from all shapes
			const updatedShapes = formData.shapes.map(shape => ({
				...shape,
				rotationSpeed: undefined,
				rotateClockwise: undefined,
				useOrbit: undefined,
			}));
			updateFormData({ shapes: updatedShapes });
		}
	};

	const handleShapeAnimationChange = (
		shapeId: string,
		field: 'rotationSpeed' | 'rotateClockwise' | 'useOrbit',
		value: number | boolean
	) => {
		const updatedShapes = formData.shapes.map(shape =>
			shape.id === shapeId ? { ...shape, [field]: value } : shape
		);
		updateFormData({ shapes: updatedShapes });
	};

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
			{/* Left: Animation Settings */}
			<div className='space-y-4'>
				<div className='flex items-center space-x-2'>
					<Checkbox
						id='enableAnimation'
						checked={formData.enableAnimation}
						onCheckedChange={handleEnableAnimationChange}
					/>
					<Label htmlFor='enableAnimation' className='cursor-pointer'>
						Enable Animation
					</Label>
				</div>

				{formData.enableAnimation ? (
					<div className='space-y-4 pl-6 border-l-2 border-yellow-200'>
						<p className='text-sm text-muted-foreground'>
							Configure animation settings for each shape:
						</p>

						{formData.shapes.map(shape => (
							<Card key={shape.id} className='p-4'>
								<div className='flex items-center gap-3 border-b pb-2 mb-3'>
									<div className='w-10 h-10 border rounded bg-white flex items-center justify-center'>
										<Svg data={shape.data} className='w-8 h-8' />
									</div>
									<p className='text-sm font-medium'>{shape.fileName}</p>
								</div>

								<div className='grid grid-cols-3 gap-3'>
									<div>
										<Label htmlFor={`speed-${shape.id}`} className='text-xs'>
											Speed (deg/s)
										</Label>
										<Input
											id={`speed-${shape.id}`}
											type='number'
											min={0}
											max={50}
											value={shape.rotationSpeed ?? 10}
											onChange={e =>
												handleShapeAnimationChange(
													shape.id,
													'rotationSpeed',
													parseInt(e.target.value) || 0
												)
											}
											className='mt-1'
										/>
									</div>

									<div>
										<Label
											htmlFor={`direction-${shape.id}`}
											className='text-xs'>
											Direction
										</Label>
										<Select
											value={
												shape.rotateClockwise === undefined
													? 'true'
													: String(shape.rotateClockwise)
											}
											onValueChange={value =>
												handleShapeAnimationChange(
													shape.id,
													'rotateClockwise',
													value === 'true'
												)
											}>
											<SelectTrigger
												id={`direction-${shape.id}`}
												className='mt-1'>
												<SelectValue />
											</SelectTrigger>
											<SelectContent>
												<SelectItem value='true'>Clockwise</SelectItem>
												<SelectItem value='false'>Counter-clockwise</SelectItem>
											</SelectContent>
										</Select>
									</div>

									<div>
										<Label htmlFor={`type-${shape.id}`} className='text-xs'>
											Type
										</Label>
										<Select
											value={
												shape.useOrbit === undefined
													? 'false'
													: String(shape.useOrbit)
											}
											onValueChange={value =>
												handleShapeAnimationChange(
													shape.id,
													'useOrbit',
													value === 'true'
												)
											}>
											<SelectTrigger id={`type-${shape.id}`} className='mt-1'>
												<SelectValue />
											</SelectTrigger>
											<SelectContent>
												<SelectItem value='false'>Rotate</SelectItem>
												<SelectItem value='true'>Orbit</SelectItem>
											</SelectContent>
										</Select>
									</div>
								</div>
							</Card>
						))}
					</div>
				) : (
					<Card className='p-6 text-center text-muted-foreground'>
						<p className='text-sm'>
							Animation is optional. Enable it to configure rotation settings
							for shapes.
						</p>
						<p className='text-xs mt-2'>
							You can skip this step by clicking &quot;Next&quot;
						</p>
					</Card>
				)}
			</div>

			{/* Right: Live Preview */}
			<div>
				<Label>Live Preview</Label>
				<Card className='mt-2 p-4 bg-gray-50'>
					<TaskGrid task={taskPreview} mode='preview' animated={true} />
				</Card>
				<p className='text-xs text-muted-foreground mt-2'>
					{formData.enableAnimation
						? 'Animation enabled'
						: 'Animation disabled'}
				</p>
			</div>
		</div>
	);
}
