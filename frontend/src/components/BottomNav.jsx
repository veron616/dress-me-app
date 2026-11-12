import React from 'react';
import { Home, Calendar, Shirt, PieChart, Settings } from 'lucide-react';

const TABS = [
  { id: 'home', label: 'Главная', icon: Home },
  { id: 'calendar', label: 'Календарь', icon: Calendar },
  { id: 'wardrobe', label: 'Гардероб', icon: Shirt },
  { id: 'season', label: 'Сезонный отчёт', icon: PieChart },
  { id: 'settings', label: 'Настройки', icon: Settings },
];

export function BottomNav({ activeTab, onSelectTab }) {
  return (
    <nav className="lg:hidden fixed bottom-0 left-0 right-0 z-50 w-full bg-white/95 backdrop-blur-md border-t border-slate-200/80 px-2 pt-2 pb-[max(0.5rem,env(safe-area-inset-bottom))] flex justify-around items-center shadow-[0_-4px_20px_rgba(15,23,42,0.05)]">
      {TABS.map(({ id, label, icon: Icon }) => {
        const active = activeTab === id;
        return (
          <button
            key={id}
            onClick={() => onSelectTab(id)}
            className="flex flex-col items-center justify-center py-1 px-1.5 flex-1 min-w-0"
          >
            <Icon
              className={`w-5 h-5 mb-1 transition-colors ${
                active ? 'text-[#2563EB] fill-blue-500/15' : 'text-slate-500'
              }`}
            />
            <span
              className={`text-[10px] leading-tight text-center truncate w-full ${
                active ? 'text-[#2563EB] font-semibold' : 'text-slate-500'
              }`}
            >
              {label}
            </span>
          </button>
        );
      })}
    </nav>
  );
}