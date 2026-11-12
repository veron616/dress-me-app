import React from 'react';
import { Home, Calendar, Shirt, PieChart, Settings, Camera } from 'lucide-react';

const NAV_ITEMS = [
  { id: 'home', label: 'Главная', icon: Home },
  { id: 'calendar', label: 'Календарь', icon: Calendar },
  { id: 'wardrobe', label: 'Гардероб', icon: Shirt },
  { id: 'season', label: 'Сезонный отчёт', icon: PieChart },
  { id: 'settings', label: 'Настройки', icon: Settings },
];

export function SidebarNav({ activeTab, onSelectTab, onOpenAddModal }) {
  return (
    <aside className="hidden lg:flex flex-col justify-between w-64 shrink-0 bg-white/75 backdrop-blur-md border-r border-white/80 p-6 min-h-screen sticky top-0">
      <div>
        <div className="text-3xl font-extrabold tracking-tight text-[#2563EB] mb-10 px-2">
          Dress me
        </div>

        <nav className="space-y-2">
          {NAV_ITEMS.map(({ id, label, icon: Icon }) => {
            const active = activeTab === id;
            return (
              <button
                key={id}
                onClick={() => onSelectTab(id)}
                className={`w-full flex items-center gap-3.5 px-4 py-3 rounded-2xl text-[15px] font-medium transition-all ${
                  active
                    ? 'bg-slate-200/75 text-slate-900 font-semibold shadow-sm'
                    : 'text-slate-600 hover:bg-white/80 hover:text-slate-900'
                }`}
              >
                <Icon className={`w-5 h-5 ${active ? 'text-[#2563EB]' : 'text-slate-500'}`} />
                {label}
              </button>
            );
          })}
        </nav>
      </div>

      <button
        onClick={onOpenAddModal}
        className="w-full flex items-center justify-center gap-2.5 py-3.5 px-4 rounded-2xl text-white font-semibold text-sm bg-gradient-to-r from-[#3B82F6] to-[#2563EB] shadow-lg shadow-blue-500/25 hover:brightness-105 active:scale-[0.99] transition-all"
      >
        <Camera className="w-5 h-5 shrink-0" />
        <span className="text-left leading-tight">
          Добавить вещь
          <span className="block text-xs font-normal text-blue-100">(AI-анализ)</span>
        </span>
      </button>
    </aside>
  );
}