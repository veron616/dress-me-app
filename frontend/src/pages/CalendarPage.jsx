import React from 'react';
import { GarmentVisual } from '../components/GarmentVisual';

export function CalendarPage({ calendar }) {
  if (!calendar) {
    return <div className="text-sm text-slate-500">Загрузка календаря образов...</div>;
  }

  return (
    <div className="space-y-6">
      <div>
        <h1 className="text-2xl font-extrabold text-slate-900">Календарь образов на неделю</h1>
        <p className="text-sm text-slate-500 mt-1">
          Планирование гардероба на ближайшие 7 дней с учётом прогноза погоды
        </p>
      </div>

      {/* Что подготовить заранее */}
      {calendar.itemsToPrepare?.length > 0 && (
        <div className="bg-white/90 rounded-3xl p-5 shadow-card border border-white">
          <h2 className="text-sm font-bold text-slate-800 mb-3">
            Вещи, которые понадобятся на этой неделе ({calendar.itemsToPrepare.length})
          </h2>
          <div className="flex gap-3 overflow-x-auto no-scrollbar">
            {calendar.itemsToPrepare.map((item) => (
              <div key={item.id} className="w-24 shrink-0 text-center">
                <GarmentVisual item={item} className="w-20 h-20 mx-auto mb-1.5" />
                <span className="text-[11px] font-medium text-slate-700 line-clamp-1">{item.type}</span>
              </div>
            ))}
          </div>
        </div>
      )}

      {/* Карточки по дням */}
      <div className="space-y-3">
        {calendar.days?.map((day) => (
          <div
            key={day.date}
            className="bg-white/90 rounded-2xl p-4 shadow-card border border-white flex flex-col sm:flex-row sm:items-center justify-between gap-4"
          >
            <div>
              <div className="text-sm font-bold text-slate-900">
                {new Date(day.date).toLocaleDateString('ru-RU', {
                  weekday: 'long',
                  day: 'numeric',
                  month: 'long',
                })}
              </div>
              <div className="text-xs text-slate-500 mt-0.5">
                {day.targetTemperature > 0 ? `+${day.targetTemperature}°C` : `${day.targetTemperature}°C`} • {day.weatherCondition}
              </div>
            </div>

            <div className="flex gap-2 flex-wrap">
              {day.items?.length > 0 ? (
                day.items.map((item) => (
                  <div
                    key={item.id}
                    className="flex items-center gap-2 bg-slate-50 px-3 py-1.5 rounded-xl border border-slate-100"
                  >
                    <GarmentVisual item={item} className="w-8 h-8" />
                    <span className="text-xs font-semibold text-slate-700">{item.type}</span>
                  </div>
                ))
              ) : (
                <span className="text-xs text-slate-400">Нет подходящих вещей</span>
              )}
            </div>
          </div>
        ))}
      </div>
    </div>
  );
}