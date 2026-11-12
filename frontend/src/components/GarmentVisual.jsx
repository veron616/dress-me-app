import React from 'react';

export function GarmentVisual({ item, className = 'w-20 h-24' }) {
  if (item?.imageUrl && (item.imageUrl.startsWith('data:image') || item.imageUrl.startsWith('http'))) {
    return (
      <img
        src={item.imageUrl}
        alt={item.type}
        className={`object-contain rounded-xl ${className}`}
      />
    );
  }

  const getEmoji = (type = '') => {
    const t = type.toLowerCase();
    if (t.includes('пальто') || t.includes('куртк') || t.includes('пуховик')) return '🧥';
    if (t.includes('свитер') || t.includes('толстовк') || t.includes('худи')) return '🧶';
    if (t.includes('футболк') || t.includes('рубашк')) return '👕';
    if (t.includes('джинс') || t.includes('брюк') || t.includes('штан')) return '👖';
    if (t.includes('ботинк') || t.includes('кроссовк') || t.includes('обув')) return '🥾';
    if (t.includes('перчатк') || t.includes('варежк')) return '🧤';
    if (t.includes('шапк')) return '🧢';
    return '👔';
  };

  return (
    <div className={`flex items-center justify-center bg-slate-100/80 rounded-xl text-4xl select-none ${className}`}>
      {getEmoji(item?.type)}
    </div>
  );
}