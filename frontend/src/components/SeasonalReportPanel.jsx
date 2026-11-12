import React, { useState } from 'react';
import { Check, ExternalLink } from 'lucide-react';
import { GarmentVisual } from './GarmentVisual';

const SEASON_NAMES_GENITIVE = {
  Winter: 'зимнему сезону',
  Spring: 'весеннему сезону',
  Summer: 'летнему сезону',
  Autumn: 'осеннему сезону',
};

export function SeasonalReportPanel({ report }) {
  const [checkedAwayIds, setCheckedAwayIds] = useState({});

  if (!report) {
    return (
      <div className="bg-white/80 rounded-3xl p-6 shadow-card animate-pulse space-y-4 h-full">
        <div className="h-7 bg-slate-200 rounded-xl w-2/3" />
        <div className="h-32 bg-slate-100 rounded-2xl" />
        <div className="h-24 bg-slate-100 rounded-2xl" />
      </div>
    );
  }

  const togglePutAway = (id) => {
    setCheckedAwayIds((prev) => ({ ...prev, [id]: !prev[id] }));
  };

  const totalNeeded = (report.toTakeOut?.length || 0) + (report.toBuy?.length || 0);
  const readiness =
    totalNeeded === 0
      ? 100
      : Math.min(100, Math.round(((report.toTakeOut?.length || 0) / totalNeeded) * 100));

  return (
    <div className="w-full h-full bg-white/70 backdrop-blur-md border border-white rounded-3xl p-5 lg:p-6 shadow-soft flex flex-col justify-between gap-6">
      <div className="space-y-6">
        {/* Заголовок отчёта */}
        <div>
          <div className="flex items-center gap-2 text-2xl font-bold text-slate-900">
            <span>🍂</span>
            <span className="text-slate-400 text-lg">→</span>
            <span>❄️</span>
            <h2>Сезонный отчёт</h2>
          </div>
          <p className="text-sm text-slate-500 mt-1">
            Подготовка к {SEASON_NAMES_GENITIVE[report.targetSeason] || 'новому сезону'}
          </p>
        </div>

        {/* Блок 1: Достать из шкафа */}
        <div>
          <h3 className="text-base font-bold text-slate-800 mb-3">Достать из шкафа</h3>
          {report.toTakeOut?.length > 0 ? (
            <div className="flex gap-3 overflow-x-auto no-scrollbar pb-1">
              {report.toTakeOut.map((item) => (
                <div
                  key={item.id}
                  className="w-32 shrink-0 bg-white rounded-2xl p-3 shadow-card border border-slate-100 flex flex-col items-center text-center"
                >
                  <GarmentVisual item={item} className="w-20 h-20 mb-2" />
                  <span className="text-xs font-semibold text-slate-800 line-clamp-1">
                    {item.type}
                  </span>
                </div>
              ))}
            </div>
          ) : (
            <div className="bg-white/80 rounded-2xl p-4 text-xs text-slate-500">
              Вещи для этого сезона пока не добавлены в гардероб.
            </div>
          )}
        </div>

        {/* Блок 2: Не хватает (Докупить) + ровные кнопки WB */}
        <div>
          <h3 className="text-base font-bold text-slate-800 mb-3">Не хватает (Докупить)</h3>
          {report.toBuy?.length > 0 ? (
            <div className="space-y-2.5">
              {report.toBuy.map((missing, idx) => (
                <div key={idx} className="flex items-stretch gap-2.5 w-full">
                  <div className="flex-1 min-w-0 overflow-hidden bg-white rounded-2xl p-3 shadow-card border border-slate-100 flex items-center gap-3">
                    <span className="text-2xl shrink-0">🧤</span>
                    <div className="min-w-0 flex-1">
                      <div className="text-xs font-bold text-slate-800 truncate">
                        {missing.categoryName}
                      </div>
                      <div className="text-[11px] text-slate-400 truncate mt-0.5">
                        {missing.reason}
                      </div>
                    </div>
                  </div>

                  <a
                    href={missing.wildberriesSearchUrl}
                    target="_blank"
                    rel="noopener noreferrer"
                    className="w-[108px] shrink-0 rounded-2xl bg-gradient-to-br from-[#9C27B0] to-[#6A1B9A] text-white px-2.5 py-2 flex items-center justify-center gap-1.5 shadow-md shadow-purple-500/20 hover:brightness-110 transition-all"
                  >
                    <span className="font-black text-sm tracking-tighter">WB</span>
                    <span className="text-[11px] font-semibold leading-tight">
                      Найти
                      <br />
                      на WB
                    </span>
                    <ExternalLink className="w-3 h-3 opacity-75 shrink-0" />
                  </a>
                </div>
              ))}
            </div>
          ) : (
            <div className="bg-emerald-50/80 text-emerald-800 rounded-2xl p-3.5 text-xs font-medium">
              Базовая капсула на сезон полностью укомплектована!
            </div>
          )}
        </div>

        {/* Блок 3: Убрать на хранение */}
        <div>
          <h3 className="text-base font-bold text-slate-800 mb-2.5">Убрать на хранение</h3>
          {report.toPutAway?.length > 0 ? (
            <div className="space-y-2">
              {report.toPutAway.map((item) => {
                const checked = !!checkedAwayIds[item.id];
                return (
                  <button
                    key={item.id}
                    onClick={() => togglePutAway(item.id)}
                    className="w-full flex items-center gap-3 text-left py-1.5 px-2 rounded-xl hover:bg-white/70 transition-colors"
                  >
                    <span
                      className={`w-5 h-5 rounded-md shrink-0 flex items-center justify-center border transition-colors ${
                        checked
                          ? 'bg-sky-100 border-sky-400 text-sky-600'
                          : 'bg-white border-slate-300'
                      }`}
                    >
                      {checked && <Check className="w-3.5 h-3.5 stroke-[3]" />}
                    </span>
                    <span
                      className={`text-sm truncate ${
                        checked ? 'line-through text-slate-400' : 'text-slate-700 font-medium'
                      }`}
                    >
                      {item.type} ({item.color})
                    </span>
                  </button>
                );
              })}
            </div>
          ) : (
            <p className="text-xs text-slate-500">Нет вещей не по сезону для уборки.</p>
          )}
        </div>
      </div>

      {/* Блок 4: Шкала AI-анализа готовности гардероба */}
      <div className="bg-white rounded-2xl p-4 shadow-card border border-slate-100">
        <div className="text-xs font-semibold text-slate-700 mb-2">
          AI Анализ: готовность гардероба к сезону — <span className="font-bold">{readiness}%</span>
        </div>
        <div className="w-full h-2 bg-slate-100 rounded-full overflow-hidden">
          <div
            className="h-full bg-gradient-to-r from-[#38BDF8] to-[#2563EB] rounded-full transition-all duration-500"
            style={{ width: `${readiness}%` }}
          />
        </div>
      </div>
    </div>
  );
}