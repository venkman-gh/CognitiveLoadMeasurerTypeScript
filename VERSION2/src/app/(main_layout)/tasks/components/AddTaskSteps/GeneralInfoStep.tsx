'use client';

import { Input } from '@/components/ui/input';
import { Label } from '@/components/ui/label';
import { TaskFormData } from './types';
import TaskGrid from '@/components/shared/TaskGrid';
import { Card } from '@/components/ui/card';
import { MUNZNER_RANKINGS } from '@/types';
import { Checkbox } from '@/components/ui/checkbox';

interface GeneralInfoStepProps {
	formData: TaskFormData;
	updateFormData: (updates: Partial<TaskFormData>) => void;
}

export default function GeneralInfoStep({
	formData,
	updateFormData,
}: GeneralInfoStepProps) {
	// Parse current munzner rankings
	const selectedRankings = formData.munznerRankingCsv
		? formData.munznerRankingCsv.split(',').map(r => r.trim())
		: [];

	const handleMunznerToggle = (ranking: string, checked: boolean) => {
		let updatedRankings: string[];
		if (checked) {
			updatedRankings = [...selectedRankings, ranking];
		} else {
			updatedRankings = selectedRankings.filter(r => r !== ranking);
		}
		updateFormData({ munznerRankingCsv: updatedRankings.join(', ') });
	};

	const handleFocus = (e: React.FocusEvent<HTMLInputElement>) => {
		e.target.select();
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
			{/* Left: Form Fields */}
			<div className='space-y-4'>
				<div>
					<Label htmlFor='description'>
						Description <span className='text-red-500'>*</span>
					</Label>
					<Input
						id='description'
						placeholder='Brief description of the task'
						value={formData.description}
						onChange={e => updateFormData({ description: e.target.value })}
					/>
				</div>

				<div className='grid grid-cols-2 gap-4'>
					<div>
						<Label htmlFor='rows'>
							Rows <span className='text-red-500'>*</span>
						</Label>
						<Input
							id='rows'
							type='number'
							min={1}
							max={20}
							value={formData.rows}
							onFocus={handleFocus}
							onChange={e =>
								updateFormData({ rows: parseInt(e.target.value) || 1 })
							}
						/>
					</div>
					<div>
						<Label htmlFor='columns'>
							Columns <span className='text-red-500'>*</span>
						</Label>
						<Input
							id='columns'
							type='number'
							min={1}
							max={20}
							value={formData.columns}
							onFocus={handleFocus}
							onChange={e =>
								updateFormData({ columns: parseInt(e.target.value) || 1 })
							}
						/>
					</div>
				</div>

				<div>
					<Label>
						Munzner Ranking <span className='text-red-500'>*</span>
					</Label>
					<p className='text-xs text-muted-foreground mb-2'>
						Select visual encoding effectiveness rankings
					</p>
					<Card className='p-3 max-h-48 overflow-y-auto'>
						<div className='space-y-2'>
							{MUNZNER_RANKINGS.map(ranking => (
								<div
									key={ranking.label}
									className='flex items-center space-x-2'>
									<Checkbox
										id={`munzner-${ranking.label}`}
										checked={selectedRankings.includes(ranking.label)}
										onCheckedChange={checked =>
											handleMunznerToggle(ranking.label, checked as boolean)
										}
									/>
									<Label
										htmlFor={`munzner-${ranking.label}`}
										className='text-sm cursor-pointer flex-1 justify-between'>
										<div className='font-medium'>{ranking.label}</div>
										<div className='text-xs text-muted-foreground'>
											{ranking.description}
										</div>
									</Label>
								</div>
							))}
						</div>
					</Card>
				</div>

				<div>
					<Label htmlFor='backgroundColor'>Background Color</Label>
					<div className='flex gap-2'>
						<Input
							id='backgroundColor'
							type='color'
							value={formData.hexBackgroundColor}
							onChange={e =>
								updateFormData({ hexBackgroundColor: e.target.value })
							}
							className='w-20 h-10 p-1 cursor-pointer'
						/>
						<Input
							type='text'
							value={formData.hexBackgroundColor}
							onChange={e =>
								updateFormData({ hexBackgroundColor: e.target.value })
							}
							placeholder='#FFFFFF'
							className='flex-1'
						/>
					</div>
				</div>
			</div>

			{/* Right: Live Preview */}
			<div>
				<Label>Live Preview</Label>
				<Card className='mt-2 p-4 bg-gray-50'>
					{formData.shapes.length > 0 ? (
						<TaskGrid task={taskPreview} mode='preview' />
					) : (
						<div className='flex items-center justify-center h-64 text-sm text-muted-foreground'>
							Preview will appear after adding shapes in the next step
						</div>
					)}
				</Card>
				<p className='text-xs text-muted-foreground mt-2'>
					Grid: {formData.rows} × {formData.columns}
				</p>
			</div>
		</div>
	);
}
