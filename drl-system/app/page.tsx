"use client";

import Link from "next/link";
import { GraduationCap, FolderOpen, CheckSquare, Settings, ArrowRight, Award } from "lucide-react";

const roles = [
  {
    icon: <GraduationCap className="w-10 h-10 text-blue-400" />,
    emoji: "🎓",
    title: "Sinh viên",
    description: "Xem điểm rèn luyện, đăng ký sự kiện, nộp minh chứng và theo dõi quá trình phê duyệt.",
    href: "/student/dashboard",
    gradient: "from-blue-500 to-blue-700",
    hoverBorder: "hover:border-blue-400",
    btnClass: "bg-blue-600 hover:bg-blue-700",
  },
  {
    icon: <FolderOpen className="w-10 h-10 text-emerald-400" />,
    emoji: "🗂️",
    title: "Ban Cán sự / CVHT / CLB",
    description: "Tạo và quản lý sự kiện, hiển thị QR điểm danh, quản lý danh sách tham gia.",
    href: "/manager/events",
    gradient: "from-emerald-500 to-emerald-700",
    hoverBorder: "hover:border-emerald-400",
    btnClass: "bg-emerald-600 hover:bg-emerald-700",
  },
  {
    icon: <CheckSquare className="w-10 h-10 text-amber-400" />,
    emoji: "✅",
    title: "Phòng GDCT & CTSV",
    description: "Duyệt minh chứng sinh viên, cộng/trừ điểm thưởng phạt, xuất bảng điểm tổng hợp.",
    href: "/approver/verify-proofs",
    gradient: "from-amber-500 to-amber-700",
    hoverBorder: "hover:border-amber-400",
    btnClass: "bg-amber-600 hover:bg-amber-700",
  },
  {
    icon: <Settings className="w-10 h-10 text-purple-400" />,
    emoji: "🛠️",
    title: "Quản trị viên",
    description: "Cấu hình tiêu chí chấm điểm, quản lý tài khoản, import dữ liệu sinh viên.",
    href: "/admin/config",
    gradient: "from-purple-500 to-purple-700",
    hoverBorder: "hover:border-purple-400",
    btnClass: "bg-purple-600 hover:bg-purple-700",
  },
];

export default function HomePage() {
  return (
    <div className="min-h-screen bg-slate-900 flex flex-col">
      {/* Header */}
      <header className="bg-gradient-to-r from-navy-dark via-navy to-navy-light shadow-2xl">
        <div className="max-w-6xl mx-auto px-6 py-8 flex items-center gap-6">
          {/* Logo placeholder */}
          <div className="w-16 h-16 rounded-2xl bg-white/10 border-2 border-white/20 flex items-center justify-center flex-shrink-0">
            <Award className="w-8 h-8 text-white" />
          </div>
          <div>
            <p className="text-blue-200 text-sm font-medium tracking-wide uppercase">
              Trường Đại học — Phòng GDCT &amp; CTSV
            </p>
            <h1 className="text-white text-2xl md:text-3xl font-bold leading-tight">
              Hệ thống Quản lý Điểm Rèn Luyện
            </h1>
            <p className="text-blue-300 text-sm mt-1">
              &amp; Phục vụ Cộng đồng · Năm học 2024-2025
            </p>
          </div>
        </div>
      </header>

      {/* Main content */}
      <main className="flex-1 flex flex-col items-center justify-center px-4 py-12">
        <div className="text-center mb-10">
          <h2 className="text-white text-xl md:text-2xl font-semibold">
            Chọn vai trò của bạn
          </h2>
          <p className="text-slate-400 mt-2 text-sm">
            Truy cập hệ thống theo đúng vai trò được phân quyền
          </p>
        </div>

        <div className="grid grid-cols-1 sm:grid-cols-2 xl:grid-cols-4 gap-6 w-full max-w-6xl">
          {roles.map((role) => (
            <div
              key={role.href}
              className={`group relative bg-slate-800 border border-slate-700 ${role.hoverBorder} rounded-2xl p-6 flex flex-col gap-4 transition-all duration-300 hover:scale-[1.03] hover:shadow-2xl cursor-pointer`}
            >
              {/* Top gradient bar */}
              <div className={`absolute inset-x-0 top-0 h-1 rounded-t-2xl bg-gradient-to-r ${role.gradient}`} />

              <div className="flex items-center gap-3 mt-2">
                <div className="p-2 rounded-xl bg-slate-700/60">
                  {role.icon}
                </div>
              </div>

              <div className="flex-1">
                <h3 className="text-white font-semibold text-lg leading-tight mb-2">
                  {role.emoji} {role.title}
                </h3>
                <p className="text-slate-400 text-sm leading-relaxed">
                  {role.description}
                </p>
              </div>

              <Link href={role.href}>
                <button
                  className={`w-full flex items-center justify-center gap-2 py-2.5 px-4 rounded-xl text-white font-medium text-sm transition-all duration-200 ${role.btnClass} group-hover:shadow-lg`}
                >
                  Truy cập
                  <ArrowRight className="w-4 h-4 group-hover:translate-x-1 transition-transform" />
                </button>
              </Link>
            </div>
          ))}
        </div>

        <div className="mt-12 text-center text-slate-500 text-xs space-y-1">
          <p>© 2024 Phòng Giáo dục Chính trị &amp; Công tác Sinh viên</p>
          <p>Phiên bản 1.0.0 · Hỗ trợ: ctsv@university.edu.vn</p>
        </div>
      </main>
    </div>
  );
}
