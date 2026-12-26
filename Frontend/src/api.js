import axios from 'axios'
import { useEffect, useState } from 'react'

// Live Server chỉ phục vụ tệp tĩnh. Vite vẫn chuyển tiếp /api như trước.
const liveServer = ['http://127.0.0.1:5500', 'http://localhost:5500'].includes(location.origin)
const client = axios.create({
  baseURL: liveServer ? 'http://127.0.0.1:5264/api/' : '/api/',
  timeout: 20000,
})
export function reset() {
  sessionStorage.removeItem('session')
  sessionStorage.removeItem('expires')
}
export async function call(path, method = 'GET', data) {
  const login = path === 'auth/login'
  const token = sessionStorage.getItem('session')
  try {
    const result = await client.request({
      url: path,
      method,
      data,
      headers: token && !login ? { Authorization: 'Bearer ' + token } : {},
    })
    if (result.data == null || result.headers['content-type']?.includes('text/html')) throw Error()
    return result.data
  } catch (e) {
    const { status, data: response } = e.response || {}
    if (status === 401 && !login && token === sessionStorage.getItem('session'))
      window.dispatchEvent(new Event('expired'))
    const field = Object.keys(response?.errors || {})[0]?.toLowerCase()
    const note = {
      password: 'Mật khẩu cần từ 12 đến 128 ký tự.',
      username:
        'Tên đăng nhập cần 3–50 ký tự, dùng chữ không dấu, số, dấu chấm, gạch dưới hoặc gạch ngang.',
      phone: 'Số điện thoại cần 8–20 chữ số.',
      insurancenumber: 'Số thẻ BHYT cần 5–30 chữ cái hoặc số.',
      dailyrate: 'Kiểm tra đơn giá giường.',
      cost: 'Chi phí phải là số nguyên trong khoảng 0 đến 1 tỷ đồng.',
    }
    throw Error(
      response?.message ||
        note[field] ||
        {
          400: 'Dữ liệu không hợp lệ. Hãy kiểm tra các trường vừa nhập.',
          401: 'Vui lòng đăng nhập lại.',
          403: 'Bạn không có quyền thực hiện thao tác này.',
          404: 'Không tìm thấy dữ liệu.',
          409: 'Dữ liệu đã thay đổi hoặc bị trùng.',
          429: 'Quá nhiều lượt đăng nhập. Vui lòng thử lại sau một phút.',
        }[status] ||
        'Không thể kết nối máy chủ. Kiểm tra API tại localhost:5264 và SQL Server.'
    )
  }
}
export function useData(path, version) {
  const key = path + '|' + version
  const [result, set] = useState({})
  useEffect(() => {
    let active = true
    if (path)
      call(path)
        .then((data) => active && set({ key, data }))
        .catch((e) => active && set({ key, error: e.message }))
    return () => {
      active = false
    }
  }, [key, path])
  return result.key === key ? result : { busy: !!path }
}
export const money = (n) => Number(n).toLocaleString('vi-VN') + ' ₫'
export const date = (d) => (d ? d.slice(0, 10).split('-').reverse().join('/') : '—')
export const time = (d) =>
  d
    ? new Date(d).toLocaleString('vi-VN', {
        hour: '2-digit',
        minute: '2-digit',
        day: '2-digit',
        month: '2-digit',
        year: 'numeric',
      })
    : '—'
export const local = (d) => {
  let t = new Date(d)
  return new Date(+t - t.getTimezoneOffset() * 60000).toISOString().slice(0, 16)
}
export const roles = {
  Admin: 'Quản trị viên',
  Doctor: 'Bác sĩ',
  Caregiver: 'Điều dưỡng',
  Nurse: 'Y tá',
  Patient: 'Bệnh nhân',
  Accountant: 'Kế toán',
}
export const clean = (s) =>
  String(s ?? '')
    .normalize('NFD')
    .replace(/[\u0300-\u036f]/g, '')
    .toLowerCase()
    .replaceAll('đ', 'd')
    .trim()
export const matches = (row, q) => clean(Object.values(row).join(' ')).includes(clean(q))
export const go = (path) => {
  location.hash = '/' + path
}
export const options = (rows, label) => rows.map((x) => [x.id, label(x)])
export const find = (rows, id, key = 'name') => rows?.find((r) => r.id === id)?.[key] || '#' + id
export const sum = (arr, k) => arr.reduce((n, r) => n + (+r[k] || 0), 0)
export const status = { Scheduled: 'Đã lên lịch', Completed: 'Đã hoàn thành', Cancelled: 'Đã hủy' }
export const field = (name, label, type = 'text', props = {}) => ({ name, label, type, ...props })
export const pick = (name, label, options, props = {}) =>
  field(name, label, 'select', { options, ...props })
export const costFields = [
  field('cost', 'Chi phí (đồng)', 'number', { max: 1e9 }),
  field('covered', 'Thuộc phạm vi BHYT', 'checkbox'),
]
export const staffRoles = Object.entries(roles).filter(([r]) => !['Admin', 'Patient'].includes(r))
