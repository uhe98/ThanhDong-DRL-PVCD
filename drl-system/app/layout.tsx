import type { Metadata } from "next";
import { Inter } from "next/font/google";
import "./globals.css";
import { Toaster } from "@/components/ui/toaster";

const inter = Inter({ subsets: ["latin", "vietnamese"] });

export const metadata: Metadata = {
  title: "Hệ thống Quản lý Điểm Rèn Luyện",
  description:
    "Hệ thống Quản lý Điểm Rèn Luyện & Phục vụ Cộng đồng - Trường Đại học",
  keywords: ["điểm rèn luyện", "sinh viên", "đại học", "quản lý"],
};

export default function RootLayout({
  children,
}: Readonly<{
  children: React.ReactNode;
}>) {
  return (
    <html lang="vi">
      <head>
        <link rel="preconnect" href="https://fonts.googleapis.com" />
        <link
          rel="preconnect"
          href="https://fonts.gstatic.com"
          crossOrigin="anonymous"
        />
      </head>
      <body className={`${inter.className} bg-slate-50 font-sans antialiased`}>
        {children}
        <Toaster />
      </body>
    </html>
  );
}
