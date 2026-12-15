'use client'

import Link from 'next/link'
import {
  BarChart,
  Bar,
  XAxis,
  YAxis,
  CartesianGrid,
  Tooltip,
  ResponsiveContainer,
  Cell,
  LabelList,
} from 'recharts'
import {
  Target,
  Clock,
  ClipboardList,
  CalendarDays,
  MapPin,
  QrCode,
  TrendingUp,
  Star,
} from 'lucide-react'
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card'
import { Badge } from '@/components/ui/badge'
import { Button } from '@/components/ui/button'

const criteriaData = [
  { name: 'TC1\nHọc tập', label: 'TC1', score: 18, max: 20, fill: '#3B82F6' },
  { name: 'TC2\nĐạo đức', label: 'TC2', score: 22, max: 25, fill: '#10B981' },
  { name: 'TC3\nPhong trào', label: 'TC3', score: 12, max: 20, fill: '#F59E0B' },
  { name: 'TC4\nCộng đồng', label: 'TC4', score: 20, max: 25, fill: '#8B5CF6' },
  { name: 'TC5\nCông dân', label: 'TC5', score: 8, max: 10, fill: '#EF4444' },
]

const upcomingEvents = [
  {
    id: 1,
    title: 'Hội thảo Khởi nghiệp Sáng tạo 2024',
    criterion: 'TC3 Phong trào',
    criterionColor: 'bg-amber-100 text-amber-700',
    accentColor: 'bg-amber-400',
    date: 'Thứ 4, 13/11/2024 • 08:00 – 11:30',
    location: 'Hội trường A, Cơ sở 1',
  },
  {
    id: 2,
    title: 'Hiến máu tình nguyện đợt 2/2024',
    criterion: 'TC4 Cộng đồng',
    criterionColor: 'bg-purple-100 text-purple-700',
    accentColor: 'bg-purple-500',
    date: 'Thứ 6, 15/11/2024 • 07:30 – 11:00',
    location: 'Sân thể thao, Cơ sở 2',
  },
  {
    id: 3,
    title: 'Seminar Trí tuệ nhân tạo & Machine Learning',
    criterion: 'TC1 Học tập',
    criterionColor: 'bg-blue-100 text-blue-700',
    accentColor: 'bg-blue-500',
    date: 'Thứ 2, 18/11/2024 • 13:30 – 16:00',
    location: 'Phòng Lab AI, Tòa nhà B',
  },
]

const CustomLabel = (props: any) => {
  const { x, y, width, value, index } = props
  const item = criteriaData[index]
  return (
    <text
      x={x + width / 2}
      y={y - 6}
      textAnchor="middle"
      fill="#374151"
      fontSize={11}
      fontWeight={600}
    >
      {`${item.score}/${item.max}`}
    </text>
  )
}

const CustomTooltip = ({ active, payload, label }: any) => {
  if (active && payload && payload.length) {
    const item = criteriaData.find((d) => d.name === label)
    return (
      <div className="bg-white border border-gray-200 rounded-lg shadow-lg p-3">
        <p className="font-semibold text-gray-800 text-sm">{label.replace('\n', ' ')}</p>
        <p className="text-sm text-gray-600">
          Điểm: <span className="font-bold text-[#1E3A8A]">{payload[0].value}</span>/{item?.max}
        </p>
      </div>
    )
  }
  return null
}

export default function StudentDashboard() {
  const totalScore = criteriaData.reduce((sum, d) => sum + d.score, 0)

  return (
    <div className="p-4 lg:p-6 space-y-6">
      {/* Header / Profile Section */}
      <div className="bg-gradient-to-r from-[#1E3A8A] to-[#2563EB] rounded-2xl p-6 text-white shadow-lg">
        <div className="flex flex-col sm:flex-row items-center sm:items-start gap-5">
          {/* Avatar */}
          <div className="w-20 h-20 rounded-full bg-white/20 border-4 border-white/30 flex items-center justify-center text-2xl font-bold flex-shrink-0 shadow-inner">
            NA
          </div>

          {/* Info */}
          <div className="flex-1 text-center sm:text-left space-y-1">
            <h1 className="text-2xl font-bold">Nguyễn Văn An</h1>
            <div className="flex flex-wrap justify-center sm:justify-start items-center gap-x-3 gap-y-1 text-blue-100 text-sm">
              <span className="flex items-center gap-1">
                <Star className="w-3.5 h-3.5" /> Mã SV: <strong className="text-white">SV001</strong>
              </span>
              <span className="hidden sm:inline text-blue-300">|</span>
              <span>
                Lớp: <strong className="text-white">21CNTT1</strong>
              </span>
            </div>
            <div className="flex justify-center sm:justify-start">
              <span className="inline-flex items-center gap-1.5 mt-1 bg-white/15 backdrop-blur-sm px-3 py-1 rounded-full text-xs font-medium">
                <CalendarDays className="w-3.5 h-3.5" />
                Học kỳ 1 • 2024-2025
              </span>
            </div>
          </div>

          {/* Score Summary */}
          <div className="flex flex-col items-center bg-white/15 backdrop-blur-sm rounded-xl px-6 py-4 border border-white/20">
            <TrendingUp className="w-5 h-5 mb-1 text-blue-200" />
            <span className="text-3xl font-black">{totalScore}</span>
            <span className="text-xs text-blue-200 font-medium">/100 điểm</span>
            <Badge className="mt-2 bg-[#10B981] text-white border-0 text-xs">
              Xếp loại Tốt
            </Badge>
          </div>
        </div>
      </div>

      {/* Quick Stats */}
      <div className="grid grid-cols-1 sm:grid-cols-3 gap-4">
        {/* Stat 1: Total Score */}
        <Card className="border-0 shadow-md hover:shadow-lg transition-shadow">
          <CardContent className="p-5">
            <div className="flex items-start justify-between">
              <div>
                <p className="text-xs font-medium text-gray-500 uppercase tracking-wide">Tổng điểm ĐRL</p>
                <div className="flex items-baseline gap-1 mt-1">
                  <span className="text-3xl font-black text-[#1E3A8A]">{totalScore}</span>
                  <span className="text-lg text-gray-400 font-semibold">/100</span>
                </div>
                <p className="text-xs text-gray-400 mt-1">Dự kiến xếp loại</p>
              </div>
              <div className="p-2.5 rounded-xl bg-blue-50">
                <Target className="w-6 h-6 text-[#1E3A8A]" />
              </div>
            </div>
            <div className="mt-3 pt-3 border-t border-gray-100 flex items-center justify-between">
              <div className="flex-1 bg-gray-100 rounded-full h-1.5">
                <div
                  className="bg-[#1E3A8A] h-1.5 rounded-full"
                  style={{ width: `${totalScore}%` }}
                />
              </div>
              <Badge variant="green" className="ml-2 text-xs font-semibold">
                Tốt
              </Badge>
            </div>
          </CardContent>
        </Card>

        {/* Stat 2: Volunteer Hours */}
        <Card className="border-0 shadow-md hover:shadow-lg transition-shadow">
          <CardContent className="p-5">
            <div className="flex items-start justify-between">
              <div>
                <p className="text-xs font-medium text-gray-500 uppercase tracking-wide">Giờ Tình nguyện</p>
                <div className="flex items-baseline gap-1 mt-1">
                  <span className="text-3xl font-black text-[#10B981]">24</span>
                  <span className="text-lg text-gray-400 font-semibold">giờ</span>
                </div>
                <p className="text-xs text-gray-400 mt-1">Tích lũy toàn khóa</p>
              </div>
              <div className="p-2.5 rounded-xl bg-emerald-50">
                <Clock className="w-6 h-6 text-[#10B981]" />
              </div>
            </div>
            <div className="mt-3 pt-3 border-t border-gray-100">
              <div className="flex items-center gap-1.5 text-xs text-emerald-600 font-medium">
                <TrendingUp className="w-3.5 h-3.5" />
                <span>+6 giờ trong HK này</span>
              </div>
            </div>
          </CardContent>
        </Card>

        {/* Stat 3: Pending */}
        <Card className="border-0 shadow-md hover:shadow-lg transition-shadow">
          <CardContent className="p-5">
            <div className="flex items-start justify-between">
              <div>
                <p className="text-xs font-medium text-gray-500 uppercase tracking-wide">Chờ duyệt</p>
                <div className="flex items-baseline gap-1 mt-1">
                  <span className="text-3xl font-black text-[#F59E0B]">2</span>
                  <span className="text-lg text-gray-400 font-semibold">minh chứng</span>
                </div>
                <p className="text-xs text-gray-400 mt-1">Đang chờ xét duyệt</p>
              </div>
              <div className="p-2.5 rounded-xl bg-amber-50">
                <ClipboardList className="w-6 h-6 text-[#F59E0B]" />
              </div>
            </div>
            <div className="mt-3 pt-3 border-t border-gray-100">
              <Badge variant="amber" className="text-xs font-semibold">
                ⏳ Đang xử lý
              </Badge>
            </div>
          </CardContent>
        </Card>
      </div>

      {/* Chart */}
      <Card className="border-0 shadow-md">
        <CardHeader className="pb-2">
          <CardTitle className="text-base font-bold text-gray-800 flex items-center gap-2">
            <TrendingUp className="w-5 h-5 text-[#1E3A8A]" />
            Điểm theo 5 Tiêu chí
          </CardTitle>
        </CardHeader>
        <CardContent>
          <div className="h-64">
            <ResponsiveContainer width="100%" height="100%">
              <BarChart
                data={criteriaData}
                margin={{ top: 20, right: 10, left: -20, bottom: 5 }}
                barSize={36}
              >
                <CartesianGrid strokeDasharray="3 3" stroke="#F3F4F6" vertical={false} />
                <XAxis
                  dataKey="name"
                  tick={{ fontSize: 11, fill: '#6B7280' }}
                  axisLine={false}
                  tickLine={false}
                  interval={0}
                />
                <YAxis
                  domain={[0, 25]}
                  tick={{ fontSize: 11, fill: '#9CA3AF' }}
                  axisLine={false}
                  tickLine={false}
                />
                <Tooltip content={<CustomTooltip />} cursor={{ fill: '#F3F4F6' }} />
                <Bar dataKey="score" radius={[6, 6, 0, 0]}>
                  {criteriaData.map((entry, index) => (
                    <Cell key={`cell-${index}`} fill={entry.fill} />
                  ))}
                  <LabelList content={<CustomLabel />} />
                </Bar>
              </BarChart>
            </ResponsiveContainer>
          </div>

          {/* Legend */}
          <div className="flex flex-wrap gap-3 mt-4 pt-4 border-t border-gray-100">
            {criteriaData.map((item) => (
              <div key={item.label} className="flex items-center gap-1.5">
                <div className="w-3 h-3 rounded-sm flex-shrink-0" style={{ backgroundColor: item.fill }} />
                <span className="text-xs text-gray-600">
                  {item.label}: <strong>{item.score}/{item.max}</strong>
                </span>
              </div>
            ))}
          </div>
        </CardContent>
      </Card>

      {/* Upcoming Events */}
      <div>
        <div className="flex items-center justify-between mb-3">
          <h2 className="text-base font-bold text-gray-800 flex items-center gap-2">
            <CalendarDays className="w-5 h-5 text-[#1E3A8A]" />
            Hoạt động sắp diễn ra
          </h2>
          <Link href="/student/events">
            <span className="text-sm text-[#1E3A8A] font-medium hover:underline">Xem tất cả →</span>
          </Link>
        </div>

        <div className="space-y-3">
          {upcomingEvents.map((event) => (
            <Card key={event.id} className="border-0 shadow-sm hover:shadow-md transition-shadow overflow-hidden">
              <CardContent className="p-0">
                <div className="flex">
                  {/* Left accent bar */}
                  <div className={`w-1.5 flex-shrink-0 ${event.accentColor}`} />

                  <div className="flex-1 p-4">
                    <div className="flex flex-wrap items-start justify-between gap-2">
                      <div className="flex-1 min-w-0">
                        <h3 className="font-semibold text-gray-800 text-sm leading-snug">{event.title}</h3>
                        <div className="flex flex-wrap gap-y-1 mt-2 text-xs text-gray-500">
                          <span className="flex items-center gap-1 mr-4">
                            <CalendarDays className="w-3.5 h-3.5 text-gray-400" />
                            {event.date}
                          </span>
                          <span className="flex items-center gap-1">
                            <MapPin className="w-3.5 h-3.5 text-gray-400" />
                            {event.location}
                          </span>
                        </div>
                      </div>
                      <span className={`text-xs px-2 py-0.5 rounded-full font-medium flex-shrink-0 ${event.criterionColor}`}>
                        {event.criterion}
                      </span>
                    </div>

                    <div className="mt-3 flex justify-end">
                      <Link href="/student/scan-qr">
                        <Button size="sm" className="text-xs gap-1.5 h-8">
                          <QrCode className="w-3.5 h-3.5" />
                          Quét QR Điểm danh
                        </Button>
                      </Link>
                    </div>
                  </div>
                </div>
              </CardContent>
            </Card>
          ))}
        </div>
      </div>
    </div>
  )
}
