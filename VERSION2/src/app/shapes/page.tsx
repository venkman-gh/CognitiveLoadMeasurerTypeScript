import { shapeImageRepository } from '@/lib/database/repositories';
import ShapesClient from './components/ShapesClient';

export default async function ShapesPage() {
	const shapes = await shapeImageRepository.getAll();

	return (
		<div className='space-y-8'>
			{/* Server-rendered header */}
			

			{/* Client component for interactive content */}
			<ShapesClient initialShapes={shapes} />
		</div>
	);
}
