import React, { useState } from 'react';
import { Trash2, RotateCcw, Plus } from 'lucide-react';
import { GarmentVisual } from '../components/GarmentVisual';
import { dressMeApi } from '../api/dressMeApi';

const SEASONS = [
  { id: '', label: 'Все' },
  { id: 'Winter', label: 'Зима' },
  { id: 'Spring', label: 'Весна' },
  { id: 'Summer', label: 'Лето' },
  { id: 'Autumn', label: 'Осень' },
  { id: 'AllSeason', label: 'Всесезонные' },
];

export function WardrobePage({ items, onRefresh, onOpenAddModal }) {
  const [selectedSeason, setSelectedSeason] = useState('');
  const [showTrash, setShowTrash] = useState(false);

  const filtered = items.filter((item) => {
    if (showTrash) return item.isDeleted;
    if (item.isDeleted) return false;
    if (selectedSeason && item.season !== selectedSeason) return false;
    return true;
  });

  const handleDelete = async (id) => {
    await dressMeApi.deleteClothingItem(id);
    onRefresh();
  };

  const handleRestore = async (id) => {
    await dressMeApi.restoreClothingItem(id);
    onRefresh();
  };

  return (
    <div className="space-y-5">
      <div className="flex flex-wrap items-center justify-between gap-3">
        <div>
          <h1 className="text-2xl font-extrabold text-slate-900">Мой гардероб</h1>
          <p className="text-xs text-slate-500">
            Удалённые вещи хранятся в корзине 30 дней и исключаются из рекомендаций
          </p>
        </div>

        <button
          onClick={onOpenAddModal}
          className="inline-flex items-center gap-1.5 px-4 py-2.5 rounded-2xl bg-[#2563EB] text-white text-xs font-semibold shadow-md"
        >
          <Plus className="w-4 h-4" />
          Добавить вещь
        </button>
      </div>

      {/* Фильтры и переключатель корзины */}
      <div className="flex flex-wrap items-center justify-between gap-2">
        <div className="flex gap-1.5 flex-wrap">
          {SEASONS.map((s) => (
            <button
              key={s.id}
              onClick={() => {
                setShowTrash(false);
                setSelectedSeason(s.id);
              }}
              className={`px-3.5 py-1.5 rounded-full text-xs font-semibold transition-colors ${
                !showTrash && selectedSeason === s.id
                  ? 'bg-[#2563EB] text-white'
                  : 'bg-white/80 text-slate-600 hover:bg-white'
              }`}
            >
              {s.label}
            </button>
          ))}
        </div>

        <button
          onClick={() => setShowTrash(!showTrash)}
          className={`px-3.5 py-1.5 rounded-full text-xs font-semibold transition-colors ${
            showTrash ? 'bg-amber-600 text-white' : 'bg-white/80 text-slate-600 hover:bg-white'
          }`}
        >
          Корзина ({items.filter((i) => i.isDeleted).length})
        </button>
      </div>

      {/* Сетка вещей */}
      {filtered.length > 0 ? (
        <div className="grid grid-cols-2 sm:grid-cols-3 gap-3.5">
          {filtered.map((item) => (
            <div
              key={item.id}
              className="bg-white/90 rounded-2xl p-3.5 shadow-card border border-white flex flex-col justify-between relative group"
            >
              <div>
                <GarmentVisual item={item} className="w-full h-32 mb-2.5" />
                <div className="text-sm font-bold text-slate-900">{item.type}</div>
                <div className="text-xs text-slate-500">
                  {item.color} • {item.minTemp > 0 ? `+${item.minTemp}` : item.minTemp}°…
                  {item.maxTemp > 0 ? `+${item.maxTemp}` : item.maxTemp}°C
                </div>
              </div>

              <div className="mt-3 pt-2 border-t border-slate-100 flex justify-end">
                {item.isDeleted ? (
                  <button
                    onClick={() => handleRestore(item.id)}
                    className="inline-flex items-center gap-1 text-xs font-semibold text-emerald-600 hover:text-emerald-700"
                  >
                    <RotateCcw className="w-3.5 h-3.5" />
                    Восстановить
                  </button>
                ) : (
                  <button
                    onClick={() => handleDelete(item.id)}
                    className="inline-flex items-center gap-1 text-xs font-medium text-slate-400 hover:text-rose-600"
                  >
                    <Trash2 className="w-3.5 h-3.5" />
                    Удалить
                  </button>
                )}
              </div>
            </div>
          ))}
        </div>
      ) : (
        <div className="bg-white/80 rounded-3xl p-8 text-center text-sm text-slate-500">
          {showTrash ? 'Корзина пуста.' : 'В этой категории пока нет вещей.'}
        </div>
      )}
    </div>
  );
}