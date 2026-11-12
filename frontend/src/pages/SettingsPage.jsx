import React, { useState } from 'react';
import { Bell, Send, LogOut } from 'lucide-react';
import { updateProfile } from 'firebase/auth';
import { auth } from '../firebase';
import { dressMeApi } from '../api/dressMeApi';

export function SettingsPage({ userName, setUserName, userEmail, coords, onLogout }) {
  const [settings, setSettings] = useState({
    morningNotificationsEnabled: true,
    seasonAlertsEnabled: true,
    weeklyRemindersEnabled: true,
  });
  const [testResult, setTestResult] = useState(null);

  const handleNameBlur = async () => {
    if (auth.currentUser && userName.trim()) {
      await updateProfile(auth.currentUser, { displayName: userName.trim() });
    }
  };

  const handleToggle = async (key) => {
    const updated = { ...settings, [key]: !settings[key] };
    setSettings(updated);
    try {
      await dressMeApi.updateNotificationSettings(updated);
    } catch {
      // Игнорируем в офлайн-режиме
    }
  };

  const handleTestPush = async () => {
    try {
      const res = await dressMeApi.triggerTestMorningPush(coords.lat, coords.lon);
      setTestResult(res);
    } catch (err) {
      alert('Ошибка вызова уведомления: ' + err.message);
    }
  };

  return (
    <div className="space-y-6 max-w-xl">
      <div>
        <h1 className="text-2xl font-extrabold text-slate-900">Настройки</h1>
        <p className="text-xs text-slate-500 mt-1">Учётная запись и управление уведомлениями</p>
      </div>

      <div className="bg-white/90 rounded-3xl p-5 shadow-card border border-white space-y-4">
        <div>
          <label className="block text-xs font-semibold text-slate-600 mb-1">Почта аккаунта</label>
          <div className="px-3.5 py-2.5 rounded-xl bg-slate-50 border border-slate-200 text-sm text-slate-600">
            {userEmail}
          </div>
        </div>

        <div>
          <label className="block text-xs font-semibold text-slate-600 mb-1">Ваше имя</label>
          <input
            type="text"
            value={userName}
            onChange={(e) => setUserName(e.target.value)}
            onBlur={handleNameBlur}
            className="w-full px-3.5 py-2.5 rounded-xl border border-slate-200 text-sm"
          />
        </div>
      </div>

      <div className="bg-white/90 rounded-3xl p-5 shadow-card border border-white space-y-4">
        <div className="flex items-center gap-2 font-bold text-slate-900 text-sm">
          <Bell className="w-4 h-4 text-[#2563EB]" />
          Push-уведомления (Firebase Cloud Messaging)
        </div>

        {[
          { key: 'morningNotificationsEnabled', label: 'Утренний образ на день (в 08:00)' },
          { key: 'seasonAlertsEnabled', label: 'Предупреждение о смене сезона' },
          { key: 'weeklyRemindersEnabled', label: 'Еженедельный план образов по воскресеньям' },
        ].map((item) => (
          <label key={item.key} className="flex items-center justify-between py-1 cursor-pointer">
            <span className="text-sm text-slate-700">{item.label}</span>
            <input
              type="checkbox"
              checked={settings[item.key]}
              onChange={() => handleToggle(item.key)}
              className="w-4 h-4 accent-[#2563EB]"
            />
          </label>
        ))}

        <button
          onClick={handleTestPush}
          className="inline-flex items-center gap-2 px-4 py-2.5 rounded-xl bg-blue-50 text-[#2563EB] text-xs font-semibold hover:bg-blue-100 transition-colors"
        >
          <Send className="w-3.5 h-3.5" />
          Проверить утреннее уведомление сейчас
        </button>

        {testResult && (
          <div className="p-3.5 rounded-2xl bg-slate-50 border border-slate-200 text-xs space-y-1">
            <div className="font-bold text-slate-900">{testResult.previewTitle}</div>
            <div className="text-slate-600">{testResult.previewBody}</div>
          </div>
        )}
      </div>

      <button
        onClick={onLogout}
        className="w-full flex items-center justify-center gap-2 py-3 rounded-2xl bg-white/90 hover:bg-rose-50 text-rose-600 border border-rose-100 font-semibold text-sm shadow-card transition-colors"
      >
        <LogOut className="w-4 h-4" />
        Выйти из аккаунта
      </button>
    </div>
  );
}