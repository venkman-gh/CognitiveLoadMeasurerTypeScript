'use client';

import { useState } from 'react';
import { Input } from '@/components/ui/input';
import {
	Card,
	CardContent,
	CardDescription,
	CardHeader,
	CardTitle,
} from '@/components/ui/card';
import { formatDate } from '@/lib/utils';
import { Search } from 'lucide-react';
import type { ShapeImage } from '@/lib/database/models';
import AddShapeDialogs from './AddShapeDialogs';
import SvgPreview from '@/components/shared/SvgPreview';
import ShapeActionDialogs from '@/app/shapes/components/ShapeActionDialogs';

interface ShapesClientProps {
	initialShapes: ShapeImage[];
}

export default function ShapesClient({ initialShapes }: ShapesClientProps) {
	const [searchTerm, setSearchTerm] = useState('');
	const [shapes, setShapes] = useState<ShapeImage[]>(initialShapes);
	const filteredShapes = shapes.filter(shape =>
		shape.fileName.toLowerCase().includes(searchTerm.toLowerCase())
	);

	// Update the shapes list by adding the new shape
	function handleShapeAdded(newShape: ShapeImage) {
		setShapes(prev => [...prev, newShape]);
	}

	// Update the shapes list by replacing the updated shape
	function handleShapeUpdated(updatedShape: ShapeImage) {
		setShapes(prev =>
			prev.map(shape => (shape.id === updatedShape.id ? updatedShape : shape))
		);
	}

	// Update the shapes list by removing the deleted shape
	function handleShapeDeleted(deletedShape: ShapeImage) {
		setShapes(prev => prev.filter(shape => shape.id !== deletedShape.id));
	}

	return (
		<div className='space-y-8'>
			{/* Header */}
			<div className='flex items-center justify-between'>
				<div>
					<h1 className='text-3xl font-bold'>Shape Library</h1>
					<p className='text-muted-foreground'>
						Manage SVG shapes for your experiments. Browse, import, and edit
						visual stimuli.
					</p>
				</div>

				<div>
					<AddShapeDialogs onShapeAdded={handleShapeAdded} />
				</div>
			</div>

			{/* Shapes overview */}
			<Card>
				<CardHeader>
					<CardTitle>Browse Shapes</CardTitle>
					<CardDescription>
						There are <b>{shapes.length}</b> shape
						{shapes.length !== 1 ? 's' : ''} in your library
					</CardDescription>
				</CardHeader>

				<CardContent>
					<div className='flex items-center space-x-2 mb-6'>
						<Search className='h-4 w-4 text-muted-foreground' />
						<Input
							placeholder='Search shapes by name...'
							value={searchTerm}
							onChange={e => setSearchTerm(e.target.value)}
							className='max-w-sm'
						/>
					</div>

					<div className='grid gap-6 md:grid-cols-2 lg:grid-cols-3 xl:grid-cols-4'>
						{filteredShapes.map(shape => (
							<Card key={shape.id} className='overflow-hidden'>
								<CardContent>
									{/* SVG preview */}
									<div className='mb-4'>
										<SvgPreview data={shape.data} />
									</div>

									{/* Shape info*/}
									<div className='space-y-2'>
										<div>
											<h3 className='font-medium text-sm truncate'>
												{shape.fileName}{shape.fileExtension}
											</h3>
											<p className='text-xs text-muted-foreground'>
												Updated on {formatDate(shape.updateAt, false)}
											</p>
										</div>

										{/* Actions */}
										<div className='flex justify-end'>
											<ShapeActionDialogs
												shape={shape}
												onShapeUpdated={handleShapeUpdated}
												onShapeDeleted={handleShapeDeleted}
											/>
										</div>
									</div>
								</CardContent>
							</Card>
						))}
					</div>

					{filteredShapes.length === 0 && (
						<div className='text-center py-12'>
							<p className='text-muted-foreground'>
								No shapes found matching your search.
							</p>
						</div>
					)}
				</CardContent>
			</Card>
		</div>
	);
}
