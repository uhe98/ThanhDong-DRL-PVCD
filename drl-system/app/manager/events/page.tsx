'use client';

import React, { useState } from 'react';
import {
  Plus,
  QrCode,
  ClipboardList,
  Pencil,
  XCircle,
  Calendar,
  Users,
  Activity,
  Clock,
  MapPin,
  Star,
  X,
} from 'lucide-react';

// ─── Types ───────────────────────────────────────────────────────────────────

type EventStatus = 'upcoming' | 'ongoing' | 'ended';

interface EventRow {
  id: string;
  name: string;
  criteria: string;
  time: string;
  registered: string;
  status: EventStatus;
}

// ─── Mock Data ────────────────────────────────────────────────────────────────

const mockEvents: EventRow[] = [
  {
    id: 'EVT001',
    name: 'Ngày hội tình nguyện Xuân 2025',
    criteria: 'Tiêu chí 4',
    time: '15/01/2025 07:00 – 17:00',
    registered: '78/100',
    status: 'ongoing',
  },
  {
    id: 'EVT002',
    name: 'Hội thảo kỹ năng mềm: Giao tiếp hiệu quả',
    criteria: 'Tiêu chí 2',
    time: '20/01/2025 13:30 – 16:30',
    registered: '45/60',
    status: 'upcoming',
  },
  {
    id: 'EVT003',
    name: 'Cuộc thi Hackathon trường 2025',
    criteria: 'Tiêu chí 3',
    time: '25/01/2025 08:00 – 20:00',
    registered: '32/50',
    status: 'upcoming',
  },
  {
    id: 'EVT004',
    name: 'Hiến máu nhân đạo đợt 1',
    criteria: 'Tiêu chí 5',
    time: '28/01/2025 07:30 – 11:30',
    registered: '20/80',
    status: 'upcoming',
  },
  {
    id: 'EVT005',
    name: 'Lễ kỷ niệm ngày thành lập Đoàn 26/3',
    criteria: 'Tiêu chí 1',
    time: '05/01/2025 08:00 – 11:00',
    registered: '120/120',
    status: 'ended',
  },
];

// ─── Status Badge ─────────────────────────────────────────────────────────────

function StatusBadge({ status }: { status: EventStatus }) {
  if (status === 'ongoing') {
    return (
      <span className="inline-flex items-center gap-1.5 px-2.5 py-1 rounded-full text-xs font-semibold bg-green-100 text-green-700">
        <span className="relative flex h-2 w-2">
          <span className="animate-ping absolute inline-flex h-full w-full rounded-full bg-green-400 opacity-75"></span>
          <span className="relative inline-flex rounded-full h-2 w-2 bg-green-500"></span>
        </span>
        Đang diễn ra
      </span>
    );
  }
  if (status === 'upcoming') {
    return (
      <span className="inline-flex items-center gap-1.5 px-2.5 py-1 rounded-full text-xs font-semibold bg-blue-100 text-blue-700">
        <Clock size={11} />
        Sắp diễn ra
      </span>
    );
  }
  return (
    <span className="inline-flex items-center gap-1.5 px-2.5 py-1 rounded-full text-xs font-semibold bg-gray-100 text-gray-500">
      Đã kết thúc
    </span>
  );
}

// ─── Create Event Modal ───────────────────────────────────────────────────────

interface CreateEventModalProps {
  open: boolean;
  onClose: () => void;
}

function CreateEventModal({ open, onClose }: CreateEventModalProps) {
  const [form, setForm] = useState({
    name: '',
    description: '',
    location: '',
    maxSlots: '',
    startTime: '',
    endTime: '',
    drlPoints: '',
    volunteerHours: '',
    criteria: '',
  });

  if (!open) return null;

  const handleSubmit = (e: React.FormEvent) => {
    e.preventDefault();
    // TODO: gọi API tạo sự kiện
    onClose();
  };

  return (
    <div className="fixed inset-0 z-50 flex items-center justify-center">
      {/* Backdrop */}
      <div
        className="absolute inset-0 bg-black/50 backdrop-blur-sm"
        onClick={onClose}
      />

      {/* Dialog */}
      <div className="relative bg-white rounded-2xl shadow-2xl w-full max-w-2xl mx-4 max-h-[90vh] overflow-y-auto">
        {/* Header */}
        <div className="flex items-center justify-between p-6 border-b border-gray-100">
          <div>
            <h2 className="text-lg font-bold text-gray-900">Tạo Sự kiện Mới</h2>
            <p className="text-sm text-gray-500 mt-0.5">Điền thông tin chi tiết cho sự kiện / hoạt động</p>
          </div>
          <button
            onClick={onClose}
            className="p-2 rounded-full text-gray-400 hover:text-gray-600 hover:bg-gray-100 transition-all"
          >
            <X size={20} />
          </button>
        </div>

        {/* Form */}
        <form onSubmit={handleSubmit} className="p-6 space-y-5">
          {/* Tên hoạt động */}
          <div>
            <label className="block text-sm font-medium text-gray-700 mb-1.5">
              Tên hoạt động <span className="text-red-500">*</span>
            </label>
            <input
              type="text"
              required
              value={form.name}
              onChange={(e) => setForm({ ...form, name: e.target.value })}
              placeholder="VD: Ngày hội tình nguyện Xuân 2025"
              className="w-full px-4 py-2.5 border border-gray-200 rounded-xl text-sm focus:outline-none focus:ring-2 focus:ring-[#1E3A8A]/30 focus:border-[#1E3A8A] transition-all"
            />
          </div>

          {/* Mô tả */}
          <div>
            <label className="block text-sm font-medium text-gray-700 mb-1.5">
              Mô tả chi tiết
            </label>
            <textarea
              value={form.description}
              onChange={(e) => setForm({ ...form, description: e.target.value })}
              placeholder="Mô tả nội dung, mục đích và yêu cầu của sự kiện..."
              rows={3}
              className="w-full px-4 py-2.5 border border-gray-200 rounded-xl text-sm focus:outline-none focus:ring-2 focus:ring-[#1E3A8A]/30 focus:border-[#1E3A8A] transition-all resize-none"
            />
          </div>

          {/* Địa điểm + Max Slots */}
          <div className="grid grid-cols-2 gap-4">
            <div>
              <label className="block text-sm font-medium text-gray-700 mb-1.5">
                <MapPin size={13} className="inline mr-1" />
                Địa điểm
              </label>
              <input
                type="text"
                value={form.location}
                onChange={(e) => setForm({ ...form, location: e.target.value })}
                placeholder="VD: Hội trường A"
                className="w-full px-4 py-2.5 border border-gray-200 rounded-xl text-sm focus:outline-none focus:ring-2 focus:ring-[#1E3A8A]/30 focus:border-[#1E3A8A] transition-all"
              />
            </div>
            <div>
              <label className="block text-sm font-medium text-gray-700 mb-1.5">
                <Users size={13} className="inline mr-1" />
                Số lượng tối đa (Slots)
              </label>
              <input
                type="number"
                min={1}
                value={form.maxSlots}
                onChange={(e) => setForm({ ...form, maxSlots: e.target.value })}
                placeholder="VD: 100"
                className="w-full px-4 py-2.5 border border-gray-200 rounded-xl text-sm focus:outline-none focus:ring-2 focus:ring-[#1E3A8A]/30 focus:border-[#1E3A8A] transition-all"
              />
            </div>
          </div>

          {/* Thời gian */}
          <div className="grid grid-cols-2 gap-4">
            <div>
              <label className="block text-sm font-medium text-gray-700 mb-1.5">
                <Clock size={13} className="inline mr-1" />
                Thời gian Bắt đầu <span className="text-red-500">*</span>
              </label>
              <input
                type="datetime-local"
                required
                value={form.startTime}
                onChange={(e) => setForm({ ...form, startTime: e.target.value })}
                className="w-full px-4 py-2.5 border border-gray-200 rounded-xl text-sm focus:outline-none focus:ring-2 focus:ring-[#1E3A8A]/30 focus:border-[#1E3A8A] transition-all"
              />
            </div>
            <div>
              <label className="block text-sm font-medium text-gray-700 mb-1.5">
                <Clock size={13} className="inline mr-1" />
                Thời gian Kết thúc <span className="text-red-500">*</span>
              </label>
              <input
                type="datetime-local"
                required
                value={form.endTime}
                onChange={(e) => setForm({ ...form, endTime: e.target.value })}
                className="w-full px-4 py-2.5 border border-gray-200 rounded-xl text-sm focus:outline-none focus:ring-2 focus:ring-[#1E3A8A]/30 focus:border-[#1E3A8A] transition-all"
              />
            </div>
          </div>

          {/* Divider */}
          <div className="relative">
            <div className="absolute inset-0 flex items-center">
              <div className="w-full border-t border-gray-200" />
            </div>
            <div className="relative flex justify-center text-sm">
              <span className="bg-white px-3 text-gray-500 font-medium">
                ⚙️ Cấu hình Điểm &amp; Giờ
              </span>
            </div>
          </div>

          {/* Điểm ĐRL + Giờ Tình nguyện */}
          <div className="grid grid-cols-2 gap-4">
            <div>
              <label className="block text-sm font-medium text-gray-700 mb-1.5">
                <Star size={13} className="inline mr-1 text-yellow-500" />
                Điểm ĐRL quy đổi
              </label>
              <input
                type="number"
                min={0}
                step={0.5}
                value={form.drlPoints}
                onChange={(e) => setForm({ ...form, drlPoints: e.target.value })}
                placeholder="VD: 5"
                className="w-full px-4 py-2.5 border border-gray-200 rounded-xl text-sm focus:outline-none focus:ring-2 focus:ring-[#1E3A8A]/30 focus:border-[#1E3A8A] transition-all"
              />
            </div>
            <div>
              <label className="block text-sm font-medium text-gray-700 mb-1.5">
                <Clock size={13} className="inline mr-1 text-blue-500" />
                Số giờ Tình nguyện
              </label>
              <input
                type="number"
                min={0}
                step={0.5}
                value={form.volunteerHours}
                onChange={(e) => setForm({ ...form, volunteerHours: e.target.value })}
                placeholder="VD: 4"
                className="w-full px-4 py-2.5 border border-gray-200 rounded-xl text-sm focus:outline-none focus:ring-2 focus:ring-[#1E3A8A]/30 focus:border-[#1E3A8A] transition-all"
              />
            </div>
          </div>

          {/* Tiêu chí */}
          <div>
            <label className="block text-sm font-medium text-gray-700 mb-1.5">
              Tiêu chí quy thuộc
            </label>
            <select
              value={form.criteria}
              onChange={(e) => setForm({ ...form, criteria: e.target.value })}
              className="w-full px-4 py-2.5 border border-gray-200 rounded-xl text-sm focus:outline-none focus:ring-2 focus:ring-[#1E3A8A]/30 focus:border-[#1E3A8A] transition-all bg-white"
            >
              <option value="">-- Chọn tiêu chí --</option>
              <option value="TC1">Tiêu chí 1 – Ý thức học tập</option>
              <option value="TC2">Tiêu chí 2 – Ý thức chấp hành nội quy</option>
              <option value="TC3">Tiêu chí 3 – Ý thức tham gia hoạt động</option>
              <option value="TC4">Tiêu chí 4 – Phẩm chất công dân</option>
              <option value="TC5">Tiêu chí 5 – Quan hệ cộng đồng</option>
            </select>
          </div>

          {/* Footer */}
          <div className="flex justify-end gap-3 pt-2">
            <button
              type="button"
              onClick={onClose}
              className="px-5 py-2.5 rounded-xl border border-gray-200 text-sm font-medium text-gray-700 hover:bg-gray-50 transition-all"
            >
              Hủy
            </button>
            <button
              type="submit"
              className="px-6 py-2.5 rounded-xl bg-[#1E3A8A] text-white text-sm font-semibold hover:bg-[#1e40af] transition-all flex items-center gap-2"
            >
              <Plus size={16} />
              Tạo Sự kiện
            </button>
          </div>
        </form>
      </div>
    </div>
  );
}

// ─── Main Page ────────────────────────────────────────────────────────────────

export default function EventsPage() {
  const [modalOpen, setModalOpen] = useState(false);

  const stats = [
    { label: 'Tổng sự kiện', value: 8, icon: <Calendar size={20} />, color: 'text-[#1E3A8A]', bg: 'bg-blue-50' },
    { label: 'Đang diễn ra', value: 1, icon: <Activity size={20} />, color: 'text-green-600', bg: 'bg-green-50' },
    { label: 'Sắp diễn ra', value: 3, icon: <Clock size={20} />, color: 'text-yellow-600', bg: 'bg-yellow-50' },
  ];

  return (
    <div className="p-6 space-y-6">
      {/* Page Header */}
      <div className="flex items-center justify-between">
        <div>
          <h1 className="text-2xl font-bold text-gray-900">Quản lý Sự kiện Phong trào</h1>
          <p className="text-sm text-gray-500 mt-1">Tạo và quản lý các sự kiện, hoạt động tình nguyện</p>
        </div>
        <button
          onClick={() => setModalOpen(true)}
          className="flex items-center gap-2 px-5 py-2.5 bg-[#1E3A8A] text-white rounded-xl text-sm font-semibold hover:bg-[#1e40af] transition-all shadow-md shadow-blue-200"
        >
          <Plus size={18} />
          Tạo mới
        </button>
      </div>

      {/* Stats Row */}
      <div className="grid grid-cols-3 gap-4">
        {stats.map((s) => (
          <div key={s.label} className="bg-white rounded-2xl border border-gray-100 p-5 flex items-center gap-4 shadow-sm">
            <div className={`w-12 h-12 ${s.bg} rounded-xl flex items-center justify-center ${s.color}`}>
              {s.icon}
            </div>
            <div>
              <p className="text-2xl font-bold text-gray-900">{s.value}</p>
              <p className="text-sm text-gray-500">{s.label}</p>
            </div>
          </div>
        ))}
      </div>

      {/* Events Table */}
      <div className="bg-white rounded-2xl border border-gray-100 shadow-sm overflow-hidden">
        <div className="px-6 py-4 border-b border-gray-100 flex items-center justify-between">
          <h2 className="font-semibold text-gray-800">Danh sách sự kiện</h2>
          <div className="flex gap-2">
            {(['all', 'upcoming', 'ongoing', 'ended'] as const).map((f) => (
              <button
                key={f}
                className="px-3 py-1.5 text-xs font-medium rounded-lg bg-gray-100 text-gray-600 hover:bg-[#1E3A8A] hover:text-white transition-all"
              >
                {f === 'all' ? 'Tất cả' : f === 'upcoming' ? 'Sắp diễn ra' : f === 'ongoing' ? 'Đang diễn ra' : 'Đã kết thúc'}
              </button>
            ))}
          </div>
        </div>

        <div className="overflow-x-auto">
          <table className="w-full">
            <thead>
              <tr className="bg-gray-50 border-b border-gray-100">
                {['STT', 'Tên sự kiện', 'Tiêu chí', 'Thời gian', 'Đăng ký', 'Trạng thái', 'Hành động'].map(
                  (col) => (
                    <th
                      key={col}
                      className="px-5 py-3 text-left text-xs font-semibold text-gray-500 uppercase tracking-wider"
                    >
                      {col}
                    </th>
                  )
                )}
              </tr>
            </thead>
            <tbody className="divide-y divide-gray-50">
              {mockEvents.map((event, idx) => (
                <tr key={event.id} className="hover:bg-gray-50/60 transition-colors">
                  <td className="px-5 py-4 text-sm text-gray-500">{idx + 1}</td>
                  <td className="px-5 py-4">
                    <p className="text-sm font-semibold text-gray-800">{event.name}</p>
                    <p className="text-xs text-gray-400 mt-0.5">{event.id}</p>
                  </td>
                  <td className="px-5 py-4">
                    <span className="inline-block px-2.5 py-1 bg-indigo-50 text-indigo-700 text-xs font-medium rounded-lg">
                      {event.criteria}
                    </span>
                  </td>
                  <td className="px-5 py-4 text-sm text-gray-600 whitespace-nowrap">{event.time}</td>
                  <td className="px-5 py-4">
                    <div className="flex items-center gap-2">
                      <div className="flex-1 bg-gray-100 rounded-full h-1.5 w-16">
                        <div
                          className="h-1.5 rounded-full bg-[#1E3A8A]"
                          style={{
                            width: `${
                              (parseInt(event.registered.split('/')[0]) /
                                parseInt(event.registered.split('/')[1])) *
                              100
                            }%`,
                          }}
                        />
                      </div>
                      <span className="text-sm text-gray-700 font-medium">{event.registered}</span>
                    </div>
                  </td>
                  <td className="px-5 py-4">
                    <StatusBadge status={event.status} />
                  </td>
                  <td className="px-5 py-4">
                    <div className="flex items-center gap-1">
                      <button
                        title="QR Display"
                        className="p-2 rounded-lg text-indigo-600 hover:bg-indigo-50 transition-all"
                      >
                        <QrCode size={16} />
                      </button>
                      <button
                        title="Điểm danh"
                        className="p-2 rounded-lg text-green-600 hover:bg-green-50 transition-all"
                      >
                        <ClipboardList size={16} />
                      </button>
                      <button
                        title="Chỉnh sửa"
                        className="p-2 rounded-lg text-yellow-600 hover:bg-yellow-50 transition-all"
                      >
                        <Pencil size={16} />
                      </button>
                      <button
                        title="Hủy sự kiện"
                        className="p-2 rounded-lg text-red-500 hover:bg-red-50 transition-all"
                      >
                        <XCircle size={16} />
                      </button>
                    </div>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>

        {/* Table footer */}
        <div className="px-6 py-3 border-t border-gray-100 flex items-center justify-between">
          <p className="text-sm text-gray-500">Hiển thị 5 / 8 sự kiện</p>
          <div className="flex gap-1">
            {[1, 2].map((p) => (
              <button
                key={p}
                className={`w-8 h-8 rounded-lg text-sm font-medium transition-all ${
                  p === 1 ? 'bg-[#1E3A8A] text-white' : 'bg-gray-100 text-gray-600 hover:bg-gray-200'
                }`}
              >
                {p}
              </button>
            ))}
          </div>
        </div>
      </div>

      {/* Create Event Modal */}
      <CreateEventModal open={modalOpen} onClose={() => setModalOpen(false)} />
    </div>
  );
}
