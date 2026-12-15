'use client';

import React, { useState, useEffect, useCallback } from 'react';
import { QRCodeSVG } from 'qrcode.react';
import { RefreshCw, StopCircle, Users, Timer, ArrowLeftRight } from 'lucide-react';

// ─── Helpers ──────────────────────────────────────────────────────────────────

function generateHmac(): string {
  return Math.random().toString(36).substring(2, 10).toUpperCase();
}

function buildQrValue(eventId: string, mode: 'CHECKIN' | 'CHECKOUT', ts: number): string {
  return `DRL_EVENT_${eventId}_${mode}_${ts}_HMAC_${generateHmac()}`;
}

function formatClock(d: Date): string {
  return d.toLocaleTimeString('vi-VN', { hour: '2-digit', minute: '2-digit', second: '2-digit', hour12: false });
}

function formatDate(d: Date): string {
  return d.toLocaleDateString('vi-VN', { weekday: 'long', year: 'numeric', month: 'long', day: 'numeric' });
}

// ─── Countdown Ring ───────────────────────────────────────────────────────────

const ROTATION_INTERVAL = 10; // seconds

function CountdownRing({ seconds }: { seconds: number }) {
  const radius = 20;
  const circumference = 2 * Math.PI * radius;
  const progress = (seconds / ROTATION_INTERVAL) * circumference;

  return (
    <div className="flex flex-col items-center gap-1">
      <svg width={56} height={56} viewBox="0 0 56 56" className="-rotate-90">
        <circle cx={28} cy={28} r={radius} fill="none" stroke="#374151" strokeWidth={4} />
        <circle
          cx={28}
          cy={28}
          r={radius}
          fill="none"
          stroke="#10B981"
          strokeWidth={4}
          strokeDasharray={circumference}
          strokeDashoffset={circumference - progress}
          strokeLinecap="round"
          className="transition-all duration-1000"
        />
      </svg>
      <span className="text-gray-400 text-xs mt-1">
        Làm mới sau: <span className="text-green-400 font-bold">{seconds}s</span>
      </span>
    </div>
  );
}

// ─── Main Page ────────────────────────────────────────────────────────────────

export default function QrDisplayPage({ params }: { params: { eventId: string } }) {
  const { eventId } = params;

  const [mode, setMode] = useState<'CHECKIN' | 'CHECKOUT'>('CHECKIN');
  const [currentTime, setCurrentTime] = useState(new Date());
  const [countdown, setCountdown] = useState(ROTATION_INTERVAL);
  const [qrTimestamp, setQrTimestamp] = useState(() => Math.floor(Date.now() / 1000));
  const [qrValue, setQrValue] = useState(() =>
    buildQrValue(eventId, 'CHECKIN', Math.floor(Date.now() / 1000))
  );
  const [checkinCount, setCheckinCount] = useState(78);
  const maxSlots = 100;

  // Event countdown (1h23m remaining demo)
  const [remainingSeconds, setRemainingSeconds] = useState(60 * 83);

  // Clock ticker
  useEffect(() => {
    const timer = setInterval(() => setCurrentTime(new Date()), 1000);
    return () => clearInterval(timer);
  }, []);

  // QR rotation ticker
  const rotateQr = useCallback(() => {
    const ts = Math.floor(Date.now() / 1000);
    setQrTimestamp(ts);
    setQrValue(buildQrValue(eventId, mode, ts));
    setCountdown(ROTATION_INTERVAL);
    // Simulate a new check-in every rotation
    setCheckinCount((c) => Math.min(c + Math.floor(Math.random() * 3), maxSlots));
  }, [eventId, mode]);

  useEffect(() => {
    const interval = setInterval(() => {
      setCountdown((c) => {
        if (c <= 1) {
          rotateQr();
          return ROTATION_INTERVAL;
        }
        return c - 1;
      });
    }, 1000);
    return () => clearInterval(interval);
  }, [rotateQr]);

  // Event remaining time ticker
  useEffect(() => {
    const timer = setInterval(() => {
      setRemainingSeconds((s) => Math.max(0, s - 1));
    }, 1000);
    return () => clearInterval(timer);
  }, []);

  const handleToggleMode = () => {
    const nextMode = mode === 'CHECKIN' ? 'CHECKOUT' : 'CHECKIN';
    setMode(nextMode);
    const ts = Math.floor(Date.now() / 1000);
    setQrTimestamp(ts);
    setQrValue(buildQrValue(eventId, nextMode, ts));
    setCountdown(ROTATION_INTERVAL);
  };

  const remainingH = Math.floor(remainingSeconds / 3600);
  const remainingM = Math.floor((remainingSeconds % 3600) / 60);
  const remainingStr =
    remainingH > 0 ? `${remainingH}g ${remainingM} phút` : `${remainingM} phút`;

  const eventName =
    eventId === 'EVT001'
      ? 'Ngày hội tình nguyện Xuân 2025'
      : `Sự kiện ${eventId}`;

  return (
    <div className="min-h-screen bg-gray-900 text-white flex flex-col overflow-hidden">
      {/* ── Top Bar ── */}
      <header className="flex items-start justify-between px-10 pt-8 pb-4">
        <div className="flex-1">
          <p className="text-gray-400 text-sm uppercase tracking-widest font-medium mb-1">
            Hệ thống Điểm Rèn Luyện · {eventId}
          </p>
          <h1 className="text-3xl font-extrabold text-white leading-tight max-w-2xl">{eventName}</h1>
        </div>

        {/* Digital Clock */}
        <div className="text-right">
          <p className="text-5xl font-mono font-bold text-white tabular-nums">
            {formatClock(currentTime)}
          </p>
          <p className="text-gray-400 text-sm mt-1 capitalize">{formatDate(currentTime)}</p>
        </div>
      </header>

      {/* ── Status pill + Toggle ── */}
      <div className="flex items-center gap-4 px-10 pb-6">
        <div
          className={`inline-flex items-center gap-2 px-4 py-2 rounded-full text-sm font-semibold ${
            mode === 'CHECKIN'
              ? 'bg-green-500/20 text-green-400 border border-green-500/30'
              : 'bg-blue-500/20 text-blue-400 border border-blue-500/30'
          }`}
        >
          <span className="text-base">{mode === 'CHECKIN' ? '🟢' : '🔵'}</span>
          {mode === 'CHECKIN' ? 'Check-in Đang mở' : 'Check-out Đang mở'}
        </div>

        <button
          onClick={handleToggleMode}
          className="flex items-center gap-2 px-4 py-2 rounded-full border border-gray-600 text-gray-300 text-sm hover:border-gray-400 hover:text-white transition-all"
        >
          <ArrowLeftRight size={14} />
          Chuyển sang {mode === 'CHECKIN' ? 'Check-out' : 'Check-in'}
        </button>
      </div>

      {/* ── Center QR Area ── */}
      <div className="flex-1 flex items-center justify-center px-10 pb-4">
        <div className="flex flex-col items-center gap-6">
          {/* QR Card */}
          <div className="bg-white p-8 rounded-3xl shadow-2xl shadow-black/50 flex flex-col items-center gap-4">
            <div className="flex items-center gap-2 mb-2">
              <span
                className={`w-2.5 h-2.5 rounded-full ${
                  mode === 'CHECKIN' ? 'bg-green-500' : 'bg-blue-500'
                }`}
              />
              <span className="text-gray-700 font-semibold text-sm">
                {mode === 'CHECKIN' ? 'Quét để Check-in' : 'Quét để Check-out'}
              </span>
            </div>

            <QRCodeSVG
              value={qrValue}
              size={280}
              level="H"
              includeMargin={false}
              fgColor="#1E3A8A"
            />

            <p className="text-gray-400 text-xs font-mono break-all max-w-xs text-center leading-relaxed">
              {qrValue}
            </p>
          </div>

          {/* Countdown Ring */}
          <CountdownRing seconds={countdown} />

          {/* Manual Refresh */}
          <button
            onClick={rotateQr}
            className="flex items-center gap-2 px-4 py-2 rounded-xl bg-gray-800 text-gray-300 text-sm hover:bg-gray-700 hover:text-white transition-all border border-gray-700"
          >
            <RefreshCw size={14} />
            Làm mới ngay
          </button>
        </div>
      </div>

      {/* ── Bottom Stats Bar ── */}
      <footer className="flex items-center justify-between px-10 py-5 bg-gray-800/60 backdrop-blur border-t border-gray-700">
        <div className="flex items-center gap-8">
          {/* Check-in count */}
          <div className="flex items-center gap-3">
            <div className="w-10 h-10 bg-green-500/20 rounded-xl flex items-center justify-center">
              <Users size={20} className="text-green-400" />
            </div>
            <div>
              <p className="text-xs text-gray-400">Đã Check-in</p>
              <p className="text-lg font-bold text-white">
                {checkinCount}
                <span className="text-gray-500 font-normal text-sm">/{maxSlots} sinh viên</span>
              </p>
            </div>
          </div>

          {/* Progress bar */}
          <div className="w-48 hidden lg:block">
            <div className="flex justify-between text-xs text-gray-400 mb-1">
              <span>Tiến độ</span>
              <span>{Math.round((checkinCount / maxSlots) * 100)}%</span>
            </div>
            <div className="h-2 bg-gray-700 rounded-full overflow-hidden">
              <div
                className="h-2 bg-green-500 rounded-full transition-all duration-500"
                style={{ width: `${(checkinCount / maxSlots) * 100}%` }}
              />
            </div>
          </div>

          {/* Remaining time */}
          <div className="flex items-center gap-3">
            <div className="w-10 h-10 bg-yellow-500/20 rounded-xl flex items-center justify-center">
              <Timer size={20} className="text-yellow-400" />
            </div>
            <div>
              <p className="text-xs text-gray-400">Sự kiện còn</p>
              <p className="text-lg font-bold text-white">{remainingStr}</p>
            </div>
          </div>
        </div>

        {/* Stop Session */}
        <button className="flex items-center gap-2 px-5 py-2.5 bg-red-600/80 hover:bg-red-600 text-white text-sm font-semibold rounded-xl transition-all border border-red-500">
          <StopCircle size={16} />
          Dừng phiên
        </button>
      </footer>
    </div>
  );
}
