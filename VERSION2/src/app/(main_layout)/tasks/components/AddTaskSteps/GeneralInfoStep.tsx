'use client';

import { Input } from '@/components/ui/input';
import { Label } from '@/components/ui/label';
import { TaskFormData } from './types';
import TaskGridPreview from '@/components/shared/TaskGridPreview';
import { Card } from '@/components/ui/card';
import { Button } from '@/components/ui/button';
import { Dices } from 'lucide-react';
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

	const handleRandomizeSolution = () => {
		updateFormData({
			solutionRow: Math.floor(Math.random() * formData.rows),
			solutionColumn: Math.floor(Math.random() * formData.columns),
		});
	};

	const handleMunznerToggle = (ranking: string, checked: boolean) => {
		let updatedRankings: string[];
		if (checked) {
			updatedRankings = [...selectedRankings, ranking];
		} else {
			updatedRankings = selectedRankings.filter(r => r !== ranking);
		}
		updateFormData({ munznerRankingCsv: updatedRankings.join(', ') });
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
							onChange={e =>
								updateFormData({ columns: parseInt(e.target.value) || 1 })
							}
						/>
					</div>
				</div>

				<div>
					<div className='flex items-center justify-between mb-2'>
						<Label>Solution Position</Label>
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
					<div className='grid grid-cols-2 gap-4'>
						<div>
							<Label htmlFor='solutionRow' className='text-xs'>
								Row (0-{formData.rows - 1})
							</Label>
							<Input
								id='solutionRow'
								type='number'
								min={0}
								max={formData.rows - 1}
								value={formData.solutionRow}
								onChange={e =>
									updateFormData({
										solutionRow: Math.max(
											0,
											Math.min(formData.rows - 1, parseInt(e.target.value) || 0)
										),
									})
								}
							/>
						</div>
						<div>
							<Label htmlFor='solutionColumn' className='text-xs'>
								Column (0-{formData.columns - 1})
							</Label>
							<Input
								id='solutionColumn'
								type='number'
								min={0}
								max={formData.columns - 1}
								value={formData.solutionColumn}
								onChange={e =>
									updateFormData({
										solutionColumn: Math.max(
											0,
											Math.min(
												formData.columns - 1,
												parseInt(e.target.value) || 0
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
						Munzner Ranking <span className='text-red-500'>*</span>
					</Label>
					<p className='text-xs text-muted-foreground mb-2'>
						Select visual encoding effectiveness rankings
					</p>
					<Card className='p-3 max-h-48 overflow-y-auto'>
						<div className='space-y-2'>
							{MUNZNER_RANKINGS.map(ranking => (
								<div key={ranking} className='flex items-center space-x-2'>
									<Checkbox
										id={`munzner-${ranking}`}
										checked={selectedRankings.includes(ranking)}
										onCheckedChange={checked =>
											handleMunznerToggle(ranking, checked as boolean)
										}
									/>
									<Label
										htmlFor={`munzner-${ranking}`}
										className='text-sm cursor-pointer flex-1'>
										{ranking}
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
						<TaskGridPreview data={previewData} mode='preview' />
					) : (
						<div className='flex items-center justify-center h-64 text-sm text-muted-foreground'>
							Preview will appear after adding shapes in the next step
						</div>
					)}
				</Card>
				<p className='text-xs text-muted-foreground mt-2'>
					Grid: {formData.rows} × {formData.columns} | Solution: (
					{formData.solutionRow}, {formData.solutionColumn})
				</p>
			</div>
		</div>
	);
}
