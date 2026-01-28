'use client';

import { useState } from 'react';
import { useAuth } from '@/features/auth/hooks/use-auth';
import { useComparisonStore } from '@/features/comparison/store/comparison-store';
import { ComparisonSlots } from '@/features/comparison/components';
import { Button } from '@/components/ui/button';
import { useRouter, usePathname } from 'next/navigation';
import { Menu, Monitor, Settings, LogOut } from 'lucide-react';
import {
  Sheet,
  SheetContent,
  SheetHeader,
  SheetTitle,
} from '@/components/ui/sheet';

export default function DashboardLayout({
  children,
}: {
  children: React.ReactNode;
}) {
  const { user, logout } = useAuth();
  const router = useRouter();
  const pathname = usePathname();
  const { slot1, slot2, removeFromSlot, clearSlots, canCompare } = useComparisonStore();
  const [mobileMenuOpen, setMobileMenuOpen] = useState(false);

  const isAdminRoute = pathname?.startsWith('/admin');
  const isEquipmentCatalog = pathname === '/equipment';

  function handleLogout() {
    logout();
    router.push('/login');
    setMobileMenuOpen(false);
  }

  function navigateTo(path: string) {
    router.push(path);
    setMobileMenuOpen(false);
  }

  return (
    <div className="min-h-screen bg-gray-50">
      {/* Top Navigation */}
      <nav className="bg-white border-b-2 border-blue-200 shadow-md">
        <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8">
          <div className="flex items-center justify-between h-16">
            {/* Desktop Layout */}
            <div className="hidden md:flex items-center gap-8 flex-1">
              <h1 className="text-xl font-bold text-blue-900 cursor-pointer" onClick={() => navigateTo('/equipment')}>
                PC Comparator
              </h1>
              <div className="flex gap-2">
                <Button
                  variant="ghost"
                  onClick={() => navigateTo('/equipment')}
                  className="font-semibold hover:bg-blue-50 hover:text-blue-900"
                >
                  Equipment
                </Button>
                {user?.role === 'Admin' && (
                  <Button
                    variant="ghost"
                    onClick={() => navigateTo('/admin/equipment')}
                    className="font-semibold hover:bg-blue-50 hover:text-blue-900"
                  >
                    Management
                  </Button>
                )}
              </div>
            </div>

            <div className="hidden md:flex items-center gap-4">
              {user && (
                <>
                  <div className="text-sm text-gray-700">
                    <span className="font-semibold">{user.name}</span>
                    <span className="text-gray-500 ml-2">({user.role})</span>
                  </div>
                  <Button
                    variant="ghost"
                    size="sm"
                    onClick={handleLogout}
                    className="font-semibold hover:bg-red-50 hover:text-red-700"
                  >
                    Logout
                  </Button>
                </>
              )}
            </div>

            {/* Mobile Layout */}
            <div className="md:hidden flex items-center justify-between w-full">
              <h1 className="text-lg font-bold text-blue-900">PC Comparator</h1>
              <Button
                variant="ghost"
                size="sm"
                onClick={() => setMobileMenuOpen(true)}
                className="p-2"
              >
                <Menu className="h-6 w-6" />
              </Button>
            </div>
          </div>
        </div>
      </nav>

      {/* Mobile Sidebar Sheet */}
      <Sheet open={mobileMenuOpen} onOpenChange={setMobileMenuOpen}>
        <SheetContent side="left" className="w-[280px] sm:w-[350px] p-0">
          <SheetHeader className="border-b-2 border-blue-200 pb-4 mb-4 bg-gradient-to-r from-blue-50 to-indigo-50 p-6">
            <SheetTitle className="text-left text-xl font-bold text-blue-900">
              PC Comparator
            </SheetTitle>
            {user && (
              <div className="text-left pt-2">
                <p className="text-sm font-semibold text-gray-900">{user.name}</p>
                <p className="text-xs text-gray-500">{user.role}</p>
              </div>
            )}
          </SheetHeader>

          <div className="flex flex-col gap-2 px-4">
            <Button
              variant="ghost"
              onClick={() => navigateTo('/equipment')}
              className="w-full justify-start font-semibold hover:bg-blue-50 hover:text-blue-900 h-12 gap-3"
            >
              <Monitor className="h-5 w-5" />
              Equipment
            </Button>
            {user?.role === 'Admin' && (
              <Button
                variant="ghost"
                onClick={() => navigateTo('/admin/equipment')}
                className="w-full justify-start font-semibold hover:bg-blue-50 hover:text-blue-900 h-12 gap-3"
              >
                <Settings className="h-5 w-5" />
                Management
              </Button>
            )}
            <div className="border-t border-gray-200 my-4" />
            <Button
              variant="ghost"
              onClick={handleLogout}
              className="w-full justify-start font-semibold hover:bg-red-50 hover:text-red-700 h-12 gap-3"
            >
              <LogOut className="h-5 w-5" />
              Logout
            </Button>
          </div>
        </SheetContent>
      </Sheet>

      {/* Main Content */}
      <main>{children}</main>

      {/* Comparison Slots (Sticky Footer) - Only show on equipment catalog page */}
      {isEquipmentCatalog && (
        <ComparisonSlots
          slot1={slot1}
          slot2={slot2}
          onRemoveSlot={removeFromSlot}
          onClear={clearSlots}
          canCompare={canCompare}
        />
      )}
    </div>
  );
}
