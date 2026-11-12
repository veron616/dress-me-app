import React, { useState } from 'react';
import { X, Upload, Sparkles, Loader2, CheckCircle2 } from 'lucide-react';
import { dressMeApi, compressImageToDataUrl } from '../api/dressMeApi';

export function AddItemModal({ isOpen, onClose, onItemAdded }) {
  const [previewUrl, setPreviewUrl] = useState('');
  const [analyzing, setAnalyzing] = useState(false);
  const [saving, setSaving] = useState(false);
  const [statusMessage, setStatusMessage] = useState('');
  const [form, setForm] = useState({
    type: '',
    color: '',
    season: 'AllSeason',
    minTemp: 5,
    maxTemp: 20,
    photoTakenAt: null,
  });

  if (!isOpen) return null;

  const handleFileSelect = async (e) => {
    const file = e.target.files?.[0];
    if (!file) return;

    setAnalyzing(true);
    setStatusMessage('');

    try {
      const compressed = await compressImageToDataUrl(file);
      setPreviewUrl(compressed);

      const result = await dressMeApi.analyzePhoto(file);
      if (result.aiAnalysis) {
        setForm({
          type: result.aiAnalysis.type || '',
          color: result.aiAnalysis.color || '',
          season: result.aiAnalysis.season || 'AllSeason',
          minTemp: result.aiAnalysis.minTemp ?? 5,
          maxTemp: result.aiAnalysis.maxTemp ?? 20,
          photoTakenAt: result.exif?.dateTaken || null,
        });
        setStatusMessage('AI распознал параметры вещи. Проверьте и сохраните.');
      } else {
        setStatusMessage(result.message || 'Заполните характеристики вещи вручную.');
      }
    } catch {
      setStatusMessage('Не удалось связаться с AI. Заполните поля вручную.');
    } finally {
      setAnalyzing(false);
    }
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    if (!form.type.trim()) return;

    setSaving(true);
    try {
      const created = await dressMeApi.addClothingItem({
        ...form,
        minTemp: Number(form.minTemp),
        maxTemp: Number(form.maxTemp),
        imageUrl: previewUrl,
      });
      onItemAdded(created);
      setPreviewUrl('');
      setForm({ type: '', color: '', season: 'AllSeason', minTemp: 5, maxTemp: 20, photoTakenAt: null });
      onClose();
    } catch (err) {
      alert('Ошибка при сохранении: ' + err.message);
    } finally {
      setSaving(false);
    }
  };

  return (
    <div className="fixed inset-0 z-50 bg-slate-900/40 backdrop-blur-sm flex items-center justify-center p-4">
      <div className="bg-white rounded-3xl max-w-md w-full p-6 shadow-2xl relative max-h-[90vh] overflow-y-auto">
        <button
          onClick={onClose}
          className="absolute top-5 right-5 p-2 rounded-full bg-slate-100 text-slate-500 hover:text-slate-800"
        >
          <X className="w-5 h-5" />
        </button>

        <h2 className="text-xl font-bold text-slate-900 flex items-center gap-2 mb-1">
          <Sparkles className="w-5 h-5 text-[#2563EB]" />
          Добавить вещь (AI-анализ)
        </h2>
        <p className="text-xs text-slate-500 mb-4">
          Загрузите фото — локальная нейросеть определит тип, цвет, сезон и температуру.
        </p>

        {/* Зона загрузки фото */}
        <label className="block border-2 border-dashed border-blue-200 hover:border-blue-400 bg-blue-50/40 rounded-2xl p-4 text-center cursor-pointer transition-colors mb-4">
          <input type="file" accept="image/*" onChange={handleFileSelect} className="hidden" />
          {analyzing ? (
            <div className="py-6 flex flex-col items-center text-blue-600">
              <Loader2 className="w-8 h-8 animate-spin mb-2" />
              <span className="text-sm font-medium">Ollama анализирует фотографию...</span>
            </div>
          ) : previewUrl ? (
            <img src={previewUrl} alt="Preview" className="h-40 mx-auto object-contain rounded-xl" />
          ) : (
            <div className="py-5 flex flex-col items-center text-slate-500">
              <Upload className="w-8 h-8 text-blue-500 mb-2" />
              <span className="text-sm font-semibold text-slate-700">Выбрать фото из галереи или камеры</span>
              <span className="text-xs text-slate-400 mt-1">JPG, PNG, WEBP</span>
            </div>
          )}
        </label>

        {statusMessage && (
          <div className="mb-4 px-3.5 py-2.5 rounded-xl bg-blue-50 text-blue-800 text-xs flex items-center gap-2">
            <CheckCircle2 className="w-4 h-4 shrink-0 text-blue-600" />
            <span>{statusMessage}</span>
          </div>
        )}

        {/* Форма верификации */}
        <form onSubmit={handleSubmit} className="space-y-3">
          <div>
            <label className="block text-xs font-semibold text-slate-600 mb-1">Тип одежды *</label>
            <input
              type="text"
              required
              placeholder="Например: Зимняя куртка"
              value={form.type}
              onChange={(e) => setForm({ ...form, type: e.target.value })}
              className="w-full px-3.5 py-2.5 rounded-xl border border-slate-200 text-sm focus:outline-none focus:border-blue-500"
            />
          </div>

          <div className="grid grid-cols-2 gap-3">
            <div>
              <label className="block text-xs font-semibold text-slate-600 mb-1">Цвет</label>
              <input
                type="text"
                placeholder="Чёрный"
                value={form.color}
                onChange={(e) => setForm({ ...form, color: e.target.value })}
                className="w-full px-3.5 py-2.5 rounded-xl border border-slate-200 text-sm focus:outline-none focus:border-blue-500"
              />
            </div>

            <div>
              <label className="block text-xs font-semibold text-slate-600 mb-1">Сезон</label>
              <select
                value={form.season}
                onChange={(e) => setForm({ ...form, season: e.target.value })}
                className="w-full px-3.5 py-2.5 rounded-xl border border-slate-200 text-sm bg-white focus:outline-none focus:border-blue-500"
              >
                <option value="Winter">Зима</option>
                <option value="Spring">Весна</option>
                <option value="Summer">Лето</option>
                <option value="Autumn">Осень</option>
                <option value="AllSeason">Всесезонная</option>
              </select>
            </div>
          </div>

          <div className="grid grid-cols-2 gap-3">
            <div>
              <label className="block text-xs font-semibold text-slate-600 mb-1">Мин. темп. (°C)</label>
              <input
                type="number"
                value={form.minTemp}
                onChange={(e) => setForm({ ...form, minTemp: e.target.value })}
                className="w-full px-3.5 py-2.5 rounded-xl border border-slate-200 text-sm focus:outline-none focus:border-blue-500"
              />
            </div>

            <div>
              <label className="block text-xs font-semibold text-slate-600 mb-1">Макс. темп. (°C)</label>
              <input
                type="number"
                value={form.maxTemp}
                onChange={(e) => setForm({ ...form, maxTemp: e.target.value })}
                className="w-full px-3.5 py-2.5 rounded-xl border border-slate-200 text-sm focus:outline-none focus:border-blue-500"
              />
            </div>
          </div>

          <button
            type="submit"
            disabled={saving || analyzing}
            className="w-full mt-2 py-3 rounded-2xl bg-gradient-to-r from-[#3B82F6] to-[#2563EB] text-white font-semibold text-sm shadow-lg shadow-blue-500/25 hover:brightness-105 disabled:opacity-50 transition-all"
          >
            {saving ? 'Сохранение в гардероб...' : 'Сохранить в гардероб'}
          </button>
        </form>
      </div>
    </div>
  );
}