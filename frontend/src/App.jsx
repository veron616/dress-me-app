import React, { useEffect, useState, useCallback } from 'react';
import { onAuthStateChanged, signOut } from 'firebase/auth';
import { auth } from './firebase';
import { dressMeApi } from './api/dressMeApi';
import { SidebarNav } from './components/SidebarNav';
import { BottomNav } from './components/BottomNav';
import { SeasonalReportPanel } from './components/SeasonalReportPanel';
import { AddItemModal } from './components/AddItemModal';
import { HomePage } from './pages/HomePage';
import { CalendarPage } from './pages/CalendarPage';
import { WardrobePage } from './pages/WardrobePage';
import { SettingsPage } from './pages/SettingsPage';
import { AuthPage } from './pages/AuthPage';

export default function App() {
  const [user, setUser] = useState(undefined); // undefined = проверка сессии, null = не вошёл
  const [activeTab, setActiveTab] = useState('home');
  const [isAddModalOpen, setIsAddModalOpen] = useState(false);
  const [userName, setUserName] = useState('Елена');

  const [coords] = useState({ lat: 57.63, lon: 39.87, city: 'Ярославль' });
  const [weather, setWeather] = useState(null);
  const [todayOutfit, setTodayOutfit] = useState(null);
  const [weeklyCalendar, setWeeklyCalendar] = useState(null);
  const [seasonalReport, setSeasonalReport] = useState(null);
  const [wardrobe, setWardrobe] = useState([]);

  useEffect(() => {
    const unsubscribe = onAuthStateChanged(auth, (firebaseUser) => {
      setUser(firebaseUser);
      if (firebaseUser) {
        const displayName =
          firebaseUser.displayName ||
          firebaseUser.email?.split('@')[0] ||
          'Пользователь';
        setUserName(displayName);
      }
    });
    return () => unsubscribe();
  }, []);

  const loadAllData = useCallback(async () => {
    if (!user) return;
    try {
      const [wData, outfitData, weekData, seasonData, itemsData] = await Promise.all([
        dressMeApi.getWeather(coords.lat, coords.lon),
        dressMeApi.getTodayOutfit(coords.lat, coords.lon),
        dressMeApi.getWeeklyCalendar(coords.lat, coords.lon),
        dressMeApi.getSeasonalReport(coords.lat, coords.lon),
        dressMeApi.getWardrobe('', true),
      ]);
      setWeather(wData);
      setTodayOutfit(outfitData);
      setWeeklyCalendar(weekData);
      setSeasonalReport(seasonData);
      setWardrobe(itemsData || []);
    } catch (err) {
      console.error('Ошибка загрузки данных с сервера:', err);
    }
  }, [user, coords.lat, coords.lon]);

  useEffect(() => {
    loadAllData();
  }, [loadAllData]);

  const handleLogout = async () => {
    await signOut(auth);
    setWardrobe([]);
    setTodayOutfit(null);
    setWeeklyCalendar(null);
    setSeasonalReport(null);
  };

  // Экран загрузки при проверке текущей сессии
  if (user === undefined) {
    return (
      <div className="min-h-screen flex items-center justify-center text-sm text-slate-500">
        Загрузка профиля...
      </div>
    );
  }

  // Если пользователь не авторизован — показываем страницу входа/регистрации
  if (!user) {
    return <AuthPage />;
  }

  const activeItemsCount = wardrobe.filter((i) => !i.isDeleted).length;

  return (
    <div className="min-h-screen w-full overflow-x-hidden flex flex-col lg:flex-row">
      <SidebarNav
        activeTab={activeTab}
        onSelectTab={setActiveTab}
        onOpenAddModal={() => setIsAddModalOpen(true)}
      />

      <header className="lg:hidden pt-4 pb-2 text-center">
        <span className="text-xl font-bold text-slate-900 tracking-tight">Dress me</span>
      </header>

      <main className="flex-1 min-w-0 w-full px-4 sm:px-6 lg:px-10 py-4 lg:py-8 pb-28 lg:pb-8 flex flex-col">
        {activeTab === 'home' ? (
          <div className="w-full max-w-[1560px] mx-auto my-auto grid grid-cols-1 lg:grid-cols-12 gap-6 xl:gap-8 items-stretch">
            <div className="lg:col-span-7 xl:col-span-8 min-w-0 flex flex-col">
              <HomePage
                userName={userName}
                cityName={coords.city}
                weather={weather}
                todayOutfit={todayOutfit}
                wardrobeCount={activeItemsCount}
                onOpenAddModal={() => setIsAddModalOpen(true)}
                onOpenCalendar={() => setActiveTab('calendar')}
              />
            </div>

            <div className="hidden lg:flex lg:col-span-5 xl:col-span-4 min-w-0 flex-col">
              <SeasonalReportPanel report={seasonalReport} />
            </div>
          </div>
        ) : (
          <div className="w-full max-w-4xl mx-auto">
            {activeTab === 'calendar' && <CalendarPage calendar={weeklyCalendar} />}

            {activeTab === 'wardrobe' && (
              <WardrobePage
                items={wardrobe}
                onRefresh={loadAllData}
                onOpenAddModal={() => setIsAddModalOpen(true)}
              />
            )}

            {activeTab === 'season' && (
              <div className="max-w-xl mx-auto">
                <SeasonalReportPanel report={seasonalReport} />
              </div>
            )}

            {activeTab === 'settings' && (
              <div className="max-w-xl mx-auto">
                <SettingsPage
                  userName={userName}
                  setUserName={setUserName}
                  userEmail={user.email}
                  coords={coords}
                  onLogout={handleLogout}
                />
              </div>
            )}
          </div>
        )}
      </main>

      <BottomNav activeTab={activeTab} onSelectTab={setActiveTab} />

      <AddItemModal
        isOpen={isAddModalOpen}
        onClose={() => setIsAddModalOpen(false)}
        onItemAdded={() => loadAllData()}
      />
    </div>
  );
}