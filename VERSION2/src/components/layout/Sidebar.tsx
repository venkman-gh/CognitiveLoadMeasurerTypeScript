'use client';

import Link from 'next/link';
import { usePathname } from 'next/navigation';
import { cn } from '@/lib/utils';
import { Button } from '@/components/ui/button';
import {
	Users,
	Shapes,
	FlaskConical,
	CheckSquare,
	X,
	Home,
} from 'lucide-react';

const navigation = [
	{ name: 'Dashboard', href: '/', icon: Home },
	{ name: 'Researchers', href: '/researchers', icon: Users },
	{ name: 'Shapes', href: '/shapes', icon: Shapes },
	{ name: 'Experiments', href: '/experiments', icon: FlaskConical },
	{ name: 'Tasks', href: '/tasks', icon: CheckSquare },
];

interface SidebarProps {
	className?: string;
}

export function Sidebar({ className }: SidebarProps) {
	const pathname = usePathname();

	return (
		<nav className={cn('flex flex-col space-y-2', className)}>
			{navigation.map(item => {
				const Icon = item.icon;
				const isActive = pathname === item.href;

				return (
					<Link key={item.name} href={item.href}>
						<Button
							variant={isActive ? 'default' : 'ghost'}
							className={cn(
								'w-full justify-start',
								isActive && 'bg-primary text-primary-foreground'
							)}>
							<Icon className='mr-2 h-4 w-4' />
							{item.name}
						</Button>
					</Link>
				);
			})}
		</nav>
	);
}

interface MobileSidebarProps {
	open: boolean;
	onClose: () => void;
}

export function MobileSidebar({ open, onClose }: MobileSidebarProps) {
	if (!open) return null;

	return (
		<div className='fixed inset-0 z-50 lg:hidden'>
			<div className='fixed inset-0 bg-black/50' onClick={onClose} />
			<div className='fixed left-0 top-0 h-full w-64 bg-background border-r p-6'>
				<div className='flex items-center justify-between mb-6'>
					<h2 className='text-lg font-semibold'>Menu</h2>
					<Button variant='ghost' size='icon' onClick={onClose}>
						<X className='h-4 w-4' />
					</Button>
				</div>
				<Sidebar />
			</div>
		</div>
	);
}
