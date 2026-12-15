// Mock data for DRL System

export interface Student {
  id: string;
  studentCode: string;
  fullName: string;
  class: string;
  faculty: string;
  major: string;
  semester: string;
  avatar: string | null;
  scores: {
    tc1: number;
    tc2: number;
    tc3: number;
    tc4: number;
    tc5: number;
    total: number;
  };
  maxScores: {
    tc1: number;
    tc2: number;
    tc3: number;
    tc4: number;
    tc5: number;
  };
  volunteerHours: number;
  pendingEvidence: number;
}

export interface Event {
  id: string;
  title: string;
  description: string;
  banner: string | null;
  startTime: string;
  endTime: string;
  location: string;
  maxSlots: number;
  registeredSlots: number;
  drlPoints: number;
  volunteerHours: number;
  criterion: string;
  status: "upcoming" | "ongoing" | "ended" | "cancelled";
  isRegistered: boolean;
  organizer: string;
}

export interface Evidence {
  id: string;
  studentCode: string;
  studentName: string;
  eventId: string | null;
  eventTitle: string;
  criterion: string;
  points: number;
  submittedAt: string;
  status: "pending" | "approved" | "rejected";
  imageUrl: string | null;
  note: string;
  rejectionReason: string | null;
}

export interface Transcript {
  id: string;
  semester: string;
  scores: {
    tc1: number;
    tc2: number;
    tc3: number;
    tc4: number;
    tc5: number;
    total: number;
    bonus: number;
    penalty: number;
  };
  rank: string;
  lockedAt: string;
}

export interface Complaint {
  id: string;
  title: string;
  content: string;
  status: "pending" | "processing" | "resolved" | "rejected";
  submittedAt: string;
  resolvedAt: string | null;
  response: string | null;
}

export const mockStudent: Student = {
  id: "stu-001",
  studentCode: "SV001",
  fullName: "Nguyễn Văn An",
  class: "21CNTT1",
  faculty: "Công nghệ Thông tin",
  major: "Kỹ thuật phần mềm",
  semester: "HK1 2024-2025",
  avatar: null,
  scores: {
    tc1: 18,
    tc2: 22,
    tc3: 12,
    tc4: 20,
    tc5: 8,
    total: 80,
  },
  maxScores: {
    tc1: 20,
    tc2: 25,
    tc3: 20,
    tc4: 25,
    tc5: 10,
  },
  volunteerHours: 24,
  pendingEvidence: 2,
};

export const mockEvents: Event[] = [
  {
    id: "evt-001",
    title: "Hiến máu nhân đạo HK1 2024-2025",
    description:
      "Chương trình hiến máu tình nguyện do Hội Chữ thập đỏ Trường tổ chức. Sinh viên tham gia sẽ được cộng điểm rèn luyện Tiêu chí 5.",
    banner: null,
    startTime: "2024-10-15T07:00:00",
    endTime: "2024-10-15T11:00:00",
    location: "Hội trường A, Cơ sở 1",
    maxSlots: 200,
    registeredSlots: 187,
    drlPoints: 5,
    volunteerHours: 4,
    criterion: "TC5",
    status: "ended",
    isRegistered: true,
    organizer: "Hội Chữ thập đỏ Trường",
  },
  {
    id: "evt-002",
    title: "Ngày hội việc làm 2024 - Career Fair",
    description:
      "Kết nối sinh viên với hơn 50 doanh nghiệp hàng đầu. Cơ hội thực tập, việc làm part-time và full-time. Sinh viên tham dự được cộng điểm TC4.",
    banner: null,
    startTime: "2024-11-20T08:00:00",
    endTime: "2024-11-20T17:00:00",
    location: "Nhà thi đấu Đa năng",
    maxSlots: 500,
    registeredSlots: 342,
    drlPoints: 3,
    volunteerHours: 0,
    criterion: "TC4",
    status: "upcoming",
    isRegistered: false,
    organizer: "Phòng Quan hệ Doanh nghiệp",
  },
  {
    id: "evt-003",
    title: "Tình nguyện mùa hè xanh - Huyện Cần Giờ",
    description:
      "Chiến dịch tình nguyện hè 2024 tại huyện Cần Giờ. Các hoạt động: dạy học, xây dựng công trình thanh niên, bảo vệ môi trường.",
    banner: null,
    startTime: "2024-07-01T06:00:00",
    endTime: "2024-07-21T18:00:00",
    location: "Huyện Cần Giờ, TP.HCM",
    maxSlots: 80,
    registeredSlots: 80,
    drlPoints: 10,
    volunteerHours: 160,
    criterion: "TC5",
    status: "ended",
    isRegistered: true,
    organizer: "Đoàn Thanh niên Trường",
  },
  {
    id: "evt-004",
    title: "Hội thảo Kỹ năng mềm - Lãnh đạo & Quản lý",
    description:
      "Hội thảo chuyên đề về kỹ năng lãnh đạo, quản lý nhóm và giao tiếp hiệu quả dành cho sinh viên năm 2-4.",
    banner: null,
    startTime: "2024-11-25T13:30:00",
    endTime: "2024-11-25T17:00:00",
    location: "Phòng hội thảo B301",
    maxSlots: 100,
    registeredSlots: 67,
    drlPoints: 2,
    volunteerHours: 0,
    criterion: "TC2",
    status: "upcoming",
    isRegistered: false,
    organizer: "CLB Kỹ năng Sinh viên",
  },
  {
    id: "evt-005",
    title: "Cuộc thi Hackathon IT 2024",
    description:
      "Cuộc thi lập trình 36 giờ liên tục với chủ đề AI & Sustainability. Giải thưởng lên đến 50 triệu đồng. Sinh viên đạt giải được cộng điểm TC3.",
    banner: null,
    startTime: "2024-12-06T08:00:00",
    endTime: "2024-12-07T20:00:00",
    location: "Trung tâm Khởi nghiệp Đổi mới sáng tạo",
    maxSlots: 150,
    registeredSlots: 98,
    drlPoints: 8,
    volunteerHours: 0,
    criterion: "TC3",
    status: "upcoming",
    isRegistered: true,
    organizer: "Khoa Công nghệ Thông tin",
  },
];

export const mockEvidences: Evidence[] = [
  {
    id: "ev-001",
    studentCode: "SV001",
    studentName: "Nguyễn Văn An",
    eventId: "evt-001",
    eventTitle: "Hiến máu nhân đạo HK1 2024-2025",
    criterion: "TC5",
    points: 5,
    submittedAt: "2024-10-15T12:00:00",
    status: "approved",
    imageUrl: null,
    note: "Giấy chứng nhận hiến máu",
    rejectionReason: null,
  },
  {
    id: "ev-002",
    studentCode: "SV001",
    studentName: "Nguyễn Văn An",
    eventId: "evt-003",
    eventTitle: "Tình nguyện mùa hè xanh - Huyện Cần Giờ",
    criterion: "TC5",
    points: 10,
    submittedAt: "2024-07-25T09:00:00",
    status: "approved",
    imageUrl: null,
    note: "Xác nhận của Ban tổ chức chiến dịch",
    rejectionReason: null,
  },
  {
    id: "ev-003",
    studentCode: "SV001",
    studentName: "Nguyễn Văn An",
    eventId: null,
    eventTitle: "Đạt giải Nhất cuộc thi Lập trình ACM 2024",
    criterion: "TC3",
    points: 8,
    submittedAt: "2024-09-10T14:30:00",
    status: "pending",
    imageUrl: null,
    note: "Giấy khen của Ban tổ chức",
    rejectionReason: null,
  },
  {
    id: "ev-004",
    studentCode: "SV001",
    studentName: "Nguyễn Văn An",
    eventId: null,
    eventTitle: "Chứng chỉ IELTS 7.0",
    criterion: "TC2",
    points: 5,
    submittedAt: "2024-08-20T10:00:00",
    status: "rejected",
    imageUrl: null,
    note: "Scan chứng chỉ IELTS",
    rejectionReason:
      "Chứng chỉ đã hết hạn. Vui lòng nộp chứng chỉ còn hiệu lực trong vòng 2 năm.",
  },
  {
    id: "ev-005",
    studentCode: "SV001",
    studentName: "Nguyễn Văn An",
    eventId: "evt-005",
    eventTitle: "Cuộc thi Hackathon IT 2024",
    criterion: "TC3",
    points: 8,
    submittedAt: "2024-11-05T16:00:00",
    status: "pending",
    imageUrl: null,
    note: "Đơn đăng ký tham dự cuộc thi",
    rejectionReason: null,
  },
];

export const mockTranscripts: Transcript[] = [
  {
    id: "tr-001",
    semester: "HK2 2023-2024",
    scores: {
      tc1: 17,
      tc2: 20,
      tc3: 10,
      tc4: 18,
      tc5: 7,
      total: 72,
      bonus: 0,
      penalty: 0,
    },
    rank: "Khá",
    lockedAt: "2024-07-15T00:00:00",
  },
  {
    id: "tr-002",
    semester: "HK1 2023-2024",
    scores: {
      tc1: 15,
      tc2: 18,
      tc3: 8,
      tc4: 15,
      tc5: 6,
      total: 62,
      bonus: 0,
      penalty: 0,
    },
    rank: "Trung bình",
    lockedAt: "2024-01-20T00:00:00",
  },
];

export const mockComplaints: Complaint[] = [
  {
    id: "cp-001",
    title: "Khiếu nại điểm TC3 bị trừ sai",
    content:
      "Tôi nhận thấy điểm TC3 học kỳ 2 năm 2023-2024 bị trừ 2 điểm mà không có lý do. Vui lòng xem xét lại.",
    status: "resolved",
    submittedAt: "2024-07-20T09:00:00",
    resolvedAt: "2024-07-25T14:00:00",
    response:
      "Sau khi xem xét, chúng tôi xác nhận có nhầm lẫn trong quá trình nhập điểm. Điểm TC3 đã được điều chỉnh lại.",
  },
  {
    id: "cp-002",
    title: "Minh chứng hoạt động tình nguyện chưa được duyệt",
    content:
      "Tôi đã nộp minh chứng tham gia hoạt động tình nguyện từ 2 tuần trước nhưng vẫn chưa được phê duyệt. Vui lòng xem xét.",
    status: "processing",
    submittedAt: "2024-11-01T10:30:00",
    resolvedAt: null,
    response: null,
  },
];

export const mockAllStudents = [
  {
    id: "stu-001",
    studentCode: "SV001",
    fullName: "Nguyễn Văn An",
    class: "21CNTT1",
    faculty: "Công nghệ Thông tin",
    total: 80,
    rank: "Tốt",
    status: "active",
  },
  {
    id: "stu-002",
    studentCode: "SV002",
    fullName: "Trần Thị Bích",
    class: "21CNTT1",
    faculty: "Công nghệ Thông tin",
    total: 92,
    rank: "Xuất sắc",
    status: "active",
  },
  {
    id: "stu-003",
    studentCode: "SV003",
    fullName: "Lê Hoàng Cường",
    class: "21CNTT2",
    faculty: "Công nghệ Thông tin",
    total: 65,
    rank: "Trung bình",
    status: "active",
  },
  {
    id: "stu-004",
    studentCode: "SV004",
    fullName: "Phạm Minh Đức",
    class: "21CNTT2",
    faculty: "Công nghệ Thông tin",
    total: 75,
    rank: "Khá",
    status: "active",
  },
  {
    id: "stu-005",
    studentCode: "SV005",
    fullName: "Nguyễn Thị Emm",
    class: "21KT1",
    faculty: "Kinh tế",
    total: 88,
    rank: "Tốt",
    status: "active",
  },
  {
    id: "stu-006",
    studentCode: "SV006",
    fullName: "Hoàng Văn Phúc",
    class: "21KT1",
    faculty: "Kinh tế",
    total: 55,
    rank: "Yếu",
    status: "active",
  },
  {
    id: "stu-007",
    studentCode: "SV007",
    fullName: "Vũ Thị Giang",
    class: "21QT1",
    faculty: "Quản trị Kinh doanh",
    total: 78,
    rank: "Khá",
    status: "active",
  },
  {
    id: "stu-008",
    studentCode: "SV008",
    fullName: "Đặng Minh Hiếu",
    class: "21QT1",
    faculty: "Quản trị Kinh doanh",
    total: 95,
    rank: "Xuất sắc",
    status: "active",
  },
  {
    id: "stu-009",
    studentCode: "SV009",
    fullName: "Bùi Thị Lan",
    class: "21NN1",
    faculty: "Ngoại ngữ",
    total: 70,
    rank: "Khá",
    status: "active",
  },
  {
    id: "stu-010",
    studentCode: "SV010",
    fullName: "Trịnh Quốc Minh",
    class: "21NN1",
    faculty: "Ngoại ngữ",
    total: 42,
    rank: "Kém",
    status: "inactive",
  },
];

export const mockManagerEvents = [
  {
    id: "mevt-001",
    title: "Workshop AI & Machine Learning",
    startTime: "2024-11-18T08:00:00",
    endTime: "2024-11-18T12:00:00",
    location: "Phòng Lab AI - B401",
    maxSlots: 50,
    registeredSlots: 45,
    attendedSlots: 38,
    drlPoints: 3,
    criterion: "TC2",
    status: "ended",
    organizer: "CLB AI & Data Science",
    qrCode: "MEVT001-2024",
  },
  {
    id: "mevt-002",
    title: "Ngày hội thể thao Chào tân sinh viên 2024",
    startTime: "2024-11-30T07:00:00",
    endTime: "2024-11-30T17:00:00",
    location: "Sân vận động Trường",
    maxSlots: 300,
    registeredSlots: 256,
    attendedSlots: 0,
    drlPoints: 4,
    criterion: "TC4",
    status: "upcoming",
    organizer: "Đoàn Thanh niên Trường",
    qrCode: "MEVT002-2024",
  },
  {
    id: "mevt-003",
    title: "Seminar Khởi nghiệp - Startup Weekend",
    startTime: "2024-12-10T08:00:00",
    endTime: "2024-12-12T20:00:00",
    location: "Trung tâm Hội nghị",
    maxSlots: 120,
    registeredSlots: 89,
    attendedSlots: 0,
    drlPoints: 6,
    criterion: "TC4",
    status: "upcoming",
    organizer: "Phòng Quan hệ Doanh nghiệp",
    qrCode: "MEVT003-2024",
  },
];

/**
 * Returns a rank label and color class based on total DRL score.
 */
export function scoreRankLabel(total: number): { label: string; color: string } {
  if (total >= 90) return { label: "Xuất sắc", color: "text-emerald-600" };
  if (total >= 80) return { label: "Tốt", color: "text-blue-600" };
  if (total >= 65) return { label: "Khá", color: "text-sky-600" };
  if (total >= 50) return { label: "Trung bình", color: "text-amber-600" };
  if (total >= 35) return { label: "Yếu", color: "text-orange-600" };
  return { label: "Kém", color: "text-red-600" };
}
