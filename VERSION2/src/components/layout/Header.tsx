'use client';

import {Button} from '@/components/ui/button';
import {Menu} from 'lucide-react';
import logo from '@/app/favicon.ico';
import Image from "next/image";

interface HeaderProps {
    onMenuClick: () => void;
}

export function Header({onMenuClick}: HeaderProps) {
    return (
        <header className='border-b bg-background px-6 py-4'>
            {/*<div className='flex items-center justify-between'>*/}
            <div className='flex items-center space-x-4'>
                <Button
                    variant='ghost'
                    size='icon'
                    className='lg:hidden'
                    onClick={onMenuClick}>
                    <Menu className='h-5 w-5'/>
                </Button>

                <Image
                    src={logo}
                    alt='Logo'
                    className='h-8 w-8 rounded'
                />

                <div>
                    <h1 className='text-2xl font-bold'>Cognitive Load Measurer</h1>
                    <p className='text-sm text-muted-foreground'>
                        Research tool for cognitive load testing
                    </p>
                </div>
            </div>
            {/*</div>*/}
        </header>
    );
}
