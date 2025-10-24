import { shapeImageRepository } from '@/lib/database/repositories';
import ShapesClient from './components/ShapesClient';

export default async function ShapesPage() {
    const shapes = await shapeImageRepository.getAll();

    return <ShapesClient initialShapes={shapes}/>
}
