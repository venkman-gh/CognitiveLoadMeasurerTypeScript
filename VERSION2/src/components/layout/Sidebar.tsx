'use client';

import Link from 'next/link';
import {usePathname} from 'next/navigation';
import {cn} from '@/lib/utils';
import {Button} from '@/components/ui/button';
import {
    Users,
    Shapes,
    FlaskConical,
    CheckSquare,
    X,
    Home,
} from 'lucide-react';

const navigationItems = [
    {
        name: 'Home', href: '/', icon: Home,
        color: 'bg-gray-100 text-gray-800',
        hoverColor: 'hover:bg-gray-100 hover:text-gray-800',
        activeHoverColor: 'hover:bg-gray-200 hover:text-gray-800'
    },
    {
        name: 'Researchers', href: '/researchers', icon: Users,
        color: 'bg-blue-100 text-blue-800',
        hoverColor: 'hover:bg-blue-100 hover:text-blue-800',
        activeHoverColor: 'hover:bg-blue-200 hover:text-blue-800'
    },
    {
        name: 'Experiments', href: '/experiments', icon: FlaskConical,
        color: 'bg-red-100 text-red-800',
        hoverColor: 'hover:bg-red-100 hover:text-red-800',
        activeHoverColor: 'hover:bg-red-200 hover:text-red-800'
    },
    {
        name: 'Tasks', href: '/tasks', icon: CheckSquare,
        color: 'bg-yellow-100 text-yellow-800',
        hoverColor: 'hover:bg-yellow-100 hover:text-yellow-800',
        activeHoverColor: 'hover:bg-yellow-200 hover:text-yellow-800'
    },
    {
        name: 'Shapes', href: '/shapes', icon: Shapes,
        color: 'bg-green-100 text-green-800',
        hoverColor: 'hover:bg-green-100 hover:text-green-800',
        activeHoverColor: 'hover:bg-green-200 hover:text-green-800'
    },
];

interface SidebarProps {
    className?: string;
}

export function Sidebar({className}: SidebarProps) {
    const pathname = usePathname();

    return (
        <nav className={cn('flex flex-col space-y-2', className)}>
            {navigationItems.map(item => {
                const Icon = item.icon;
                const isActive =
                    item.href === '/'
                        ? pathname === '/'
                        : pathname.startsWith(item.href);

                return (
                    <Link key={item.name} href={item.href}>
                        <Button
                            variant='ghost'
                            className={cn(
                                'w-full justify-start',
                                isActive ? [item.color, item.activeHoverColor] : item.hoverColor
                            )}>
                            <Icon className='mr-2 h-4 w-4'/>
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

export function MobileSidebar({open, onClose}: MobileSidebarProps) {
    if (!open) return null;

    return (
        <div className='fixed inset-0 z-50 lg:hidden'>
            <div className='fixed inset-0 bg-black/50' onClick={onClose}/>

            <div className='fixed left-0 top-0 h-full w-64 bg-background border-r p-6'>
                <div className='flex items-center justify-between mb-6'>
                    <h2 className='text-lg font-semibold'>Menu</h2>
                    <Button variant='ghost' size='icon' onClick={onClose}>
                        <X className='h-4 w-4'/>
                    </Button>
                </div>
                <Sidebar/>
            </div>
        </div>
    );
}
