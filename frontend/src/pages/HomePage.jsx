import React from 'react';
import { Camera } from 'lucide-react';
import { GarmentVisual } from '../components/GarmentVisual';

const DAY_NAMES = ['Вс', 'Пн', 'Вт', 'Ср', 'Чт', 'Пт', 'Сб'];

export function HomePage({
  userName,
  cityName,
  weather,
  todayOutfit,
  wardrobeCount,
  onOpenAddModal,
  onOpenCalendar,
}) {
  const currentTemp = weather?.current?.temperature ?? 5;
  const condition = weather?.current?.condition ?? 'Загрузка погоды...';

  const getWeatherEmoji = (code = 0) => {
    if (code === 0) return '☀️';
    if (code <= 3) return '⛅';
    if (code >= 71 && code <= 86) return '❄️';
    if (code >= 51) return '🌧️';
    return '☁️';
  };

  return (
    <div className="h-full flex flex-col justify-between gap-6">
      {/* Приветствие и плашка погоды */}
      <div>
        <h1 className="text-3xl sm:text-4xl font-extrabold text-slate-900 tracking-tight">
          Привет, {userName}! 👋
        </h1>

        <div className="inline-flex items-center gap-2.5 mt-3 px-4 py-2 rounded-full bg-white/90 shadow-card border border-white text-sm font-medium text-slate-700">
          <span className="font-semibold text-slate-900">{cityName}</span>
          <span className="text-slate-300">•</span>
          <span className="font-bold text-slate-900">
            {currentTemp > 0 ? `+${Math.round(currentTemp)}°C` : `${Math.round(currentTemp)}°C`}
          </span>
          <span className="text-base">{getWeatherEmoji(weather?.current?.weatherCode)}</span>
          <span className="text-slate-600">{condition}</span>
        </div>
      </div>

      {/* Главная карточка: AI-РЕКОМЕНДАЦИЯ НА СЕГОДНЯ */}
      <div className="flex-1 bg-white/90 backdrop-blur-md rounded-[28px] p-6 lg:p-7 shadow-soft border border-white flex flex-col justify-between min-h-[280px]">
        <div className="text-center text-xs font-bold tracking-widest uppercase text-slate-500 mb-4">
          AI-РЕКОМЕНДАЦИЯ НА СЕГОДНЯ
        </div>

        {todayOutfit?.items?.length > 0 ? (
          <div className="grid grid-cols-2 sm:grid-cols-4 gap-3.5 my-auto">
            {todayOutfit.items.map((item) => (
              <div
                key={item.id}
                className="bg-slate-50/90 rounded-2xl p-3 flex flex-col items-center justify-center text-center border border-slate-100"
              >
                <GarmentVisual item={item} className="w-24 h-28 mb-2" />
                <span className="text-xs font-semibold text-slate-800 line-clamp-1">
                  {item.type}
                </span>
              </div>
            ))}
          </div>
        ) : (
          <div className="my-auto py-10 text-center bg-slate-50/70 rounded-2xl px-4">
            <p className="text-sm font-medium text-slate-700">
              Пока недостаточно вещей для автоматического комплекта
            </p>
            <p className="text-xs text-slate-500 mt-1">
              Добавьте куртку, свитер, джинсы и обувь через кнопку ниже
            </p>
          </div>
        )}

        {/* Описание образа от стилиста */}
        <div className="space-y-1.5 mt-5 pt-4 border-t border-slate-100">
          <p className="text-[15px] font-semibold text-slate-900 leading-snug">
            🧥{' '}
            {todayOutfit?.items?.length > 0
              ? `${todayOutfit.items.map((i) => i.type).join(', ')}. Оптимально под текущую погоду (${condition.toLowerCase()}).`
              : 'Добавьте первые вещи в цифровой гардероб для персональных советов.'}
          </p>

          {todayOutfit?.tips?.map((tip, idx) => (
            <p key={idx} className="text-xs text-amber-700 font-medium">
              • {tip}
            </p>
          ))}

          <p className="text-xs text-slate-400 pt-0.5">
            Подобрано из {wardrobeCount} вещей вашего гардероба
          </p>
        </div>
      </div>

      {/* Кнопка добавления вещи для мобильного экрана */}
      <button
        onClick={onOpenAddModal}
        className="lg:hidden w-full flex items-center justify-center gap-2.5 py-3.5 px-5 rounded-full text-white font-semibold text-base bg-gradient-to-r from-[#38BDF8] to-[#2563EB] shadow-lg shadow-blue-500/25 active:scale-[0.99] transition-all"
      >
        <Camera className="w-5 h-5" />
        <span>Добавить вещь (AI-анализ)</span>
      </button>

      {/* Прогноз на неделю */}
      <div>
        <div className="flex items-center justify-between mb-3">
          <h2 className="text-lg font-bold text-slate-900">Прогноз на неделю</h2>
          <button
            onClick={onOpenCalendar}
            className="text-xs font-semibold text-[#2563EB] hover:underline"
          >
            Подробнее →
          </button>
        </div>

        <div className="grid grid-cols-7 gap-2 sm:gap-3">
          {(weather?.daily || []).slice(0, 7).map((day) => {
            const d = new Date(day.date);
            const dayLabel = DAY_NAMES[d.getDay()];
            const maxT = Math.round(day.tempMax);
            return (
              <button
                key={day.date}
                onClick={onOpenCalendar}
                className="bg-white/90 hover:bg-white rounded-2xl py-3.5 px-1.5 shadow-card border border-white flex flex-col items-center justify-between transition-transform hover:-translate-y-0.5"
              >
                <span className="text-xs font-semibold text-slate-600">{dayLabel}</span>
                <span className="text-xl my-2">{getWeatherEmoji(day.weatherCode)}</span>
                <span className="text-xs font-bold text-slate-900">
                  {maxT > 0 ? `+${maxT}°` : `${maxT}°`}
                </span>
                <span className="text-base mt-2 opacity-80">
                  {maxT <= 5 ? '🧥' : maxT <= 16 ? '🧶' : '👕'}
                </span>
              </button>
            );
          })}
        </div>
      </div>
    </div>
  );
}