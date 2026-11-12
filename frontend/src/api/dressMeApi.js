import { auth } from '../firebase';

const API_BASE = import.meta.env.VITE_API_URL || 'https://localhost:7230/api';

async function getAuthHeaders(isJson = true) {
  const headers = {};
  if (isJson) {
    headers['Content-Type'] = 'application/json';
  }

  const currentUser = auth.currentUser;
  if (currentUser) {
    const token = await currentUser.getIdToken();
    headers['Authorization'] = `Bearer ${token}`;
  }

  return headers;
}

async function request(path, options = {}) {
  const res = await fetch(`${API_BASE}${path}`, options);
  if (!res.ok) {
    const errText = await res.text();
    throw new Error(errText || `Ошибка сервера: ${res.status}`);
  }
  if (res.status === 204) return null;
  return res.json();
}

export const dressMeApi = {
  getWeather: async (lat = 57.63, lon = 39.87) =>
    request(`/weather?lat=${lat}&lon=${lon}`, { headers: await getAuthHeaders(false) }),

  analyzePhoto: async (file) => {
    const formData = new FormData();
    formData.append('file', file);
    return request('/wardrobe/analyze', {
      method: 'POST',
      headers: await getAuthHeaders(false),
      body: formData,
    });
  },

  getWardrobe: async (season = '', includeDeleted = false) => {
    const params = new URLSearchParams();
    if (season) params.set('season', season);
    if (includeDeleted) params.set('includeDeleted', 'true');
    return request(`/wardrobe?${params.toString()}`, { headers: await getAuthHeaders(false) });
  },

  addClothingItem: async (payload) =>
    request('/wardrobe', {
      method: 'POST',
      headers: await getAuthHeaders(true),
      body: JSON.stringify(payload),
    }),

  deleteClothingItem: async (id) =>
    request(`/wardrobe/${id}`, {
      method: 'DELETE',
      headers: await getAuthHeaders(false),
    }),

  restoreClothingItem: async (id) =>
    request(`/wardrobe/${id}/restore`, {
      method: 'POST',
      headers: await getAuthHeaders(false),
    }),

  getTodayOutfit: async (lat = 57.63, lon = 39.87) =>
    request(`/outfits/today?lat=${lat}&lon=${lon}`, { headers: await getAuthHeaders(false) }),

  getWeeklyCalendar: async (lat = 57.63, lon = 39.87) =>
    request(`/outfits/week?lat=${lat}&lon=${lon}`, { headers: await getAuthHeaders(false) }),

  getSeasonalReport: async (lat = 57.63, lon = 39.87) =>
    request(`/season/report?lat=${lat}&lon=${lon}`, { headers: await getAuthHeaders(false) }),

  registerDevice: async (payload) =>
    request('/notifications/register', {
      method: 'POST',
      headers: await getAuthHeaders(true),
      body: JSON.stringify(payload),
    }),

  updateNotificationSettings: async (payload) =>
    request('/notifications/settings', {
      method: 'PUT',
      headers: await getAuthHeaders(true),
      body: JSON.stringify(payload),
    }),

  triggerTestMorningPush: async (lat = 57.63, lon = 39.87) =>
    request(`/notifications/test-morning?lat=${lat}&lon=${lon}`, {
      method: 'POST',
      headers: await getAuthHeaders(false),
    }),
};

export function compressImageToDataUrl(file, maxWidth = 420) {
  return new Promise((resolve) => {
    const reader = new FileReader();
    reader.onload = (e) => {
      const img = new Image();
      img.onload = () => {
        const scale = Math.min(1, maxWidth / img.width);
        const canvas = document.createElement('canvas');
        canvas.width = img.width * scale;
        canvas.height = img.height * scale;
        const ctx = canvas.getContext('2d');
        ctx.drawImage(img, 0, 0, canvas.width, canvas.height);
        resolve(canvas.toDataURL('image/jpeg', 0.78));
      };
      img.src = e.target.result;
    };
    reader.readAsDataURL(file);
  });
}