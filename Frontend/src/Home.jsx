import React from 'react'
import {
  Users,
  BedDouble,
  ClipboardList,
  DoorOpen,
  ArrowUpRight,
  Wallet,
  ReceiptText,
  ShieldPlus,
  CalendarDays,
  Activity,
} from 'lucide-react'
import { useApp, Title, Table, Tag } from './ui'
import { sum, time, go, local, money } from './api'

export function StayTag({ row }) {
  return row.dischargedAt ? <Tag tone="gray">Đã ra viện</Tag> : <Tag>Đang điều trị</Tag>
}
export function Metrics({ items }) {
  return (
    <div className="metrics">
      {items.map(([label, val, Icon, path], i) => (
        <button key={label} className={'card metric tone' + i} onClick={() => go(path)}>
          <div>
            <span>{label}</span>
            <strong>{val}</strong>
          </div>
          <i>
            <Icon />
          </i>
        </button>
      ))}
    </div>
  )
}
export default function Home() {
  const {
    user,
    admin,
    finance,
    patient,
    beds,
    admissions,
    patients,
    invoices,
    wards,
    departments,
  } = useApp()
  const active = admissions.filter((a) => !a.dischargedAt)
  const used = beds.filter((b) => b.occupied).length,
    total = beds.filter((b) => b.isActive).length
  const days = Array.from({ length: 7 }, (_, i) => {
    const d = new Date()
    d.setDate(d.getDate() - 6 + i)
    const key = local(d).slice(0, 10)
    const count = (field) =>
      admissions.filter((a) => a[field] && local(a[field]).startsWith(key)).length
    return [key.slice(8) + '/' + key.slice(5, 7), count('admittedAt'), count('dischargedAt')]
  })
  const max = Math.max(1, ...days.flatMap((d) => d.slice(1)))
  const unpaid = invoices.filter((i) => !i.paidAt)
  const stats =
    finance || patient
      ? [
          patient
            ? ['Đợt nhập viện', admissions.length, ClipboardList, 'admissions']
            : ['Hóa đơn', invoices.length, ReceiptText, 'invoices'],
          ['Chưa thanh toán', unpaid.length, Wallet, 'invoices'],
          ['BHYT chi trả', money(sum(invoices, 'insuranceAmount')), ShieldPlus, 'invoices'],
          [
            patient ? 'Còn phải trả' : 'Còn phải thu',
            money(sum(unpaid, 'patientDue')),
            ReceiptText,
            'invoices',
          ],
        ]
      : [
          ['Bệnh nhân', patients.length, Users, 'patients'],
          ['Đang điều trị', active.length, Activity, 'admissions'],
          ['Giường trống', total - used, BedDouble, 'beds/free'],
          ['Phòng bệnh', wards.length, DoorOpen, 'wards'],
        ]
  return (
    <>
      <Title
        title="Tổng quan"
        sub={
          'Xin chào, ' +
          user.username +
          '! ' +
          (patient
            ? 'Theo dõi quá trình điều trị và viện phí của bạn.'
            : finance
              ? 'Theo dõi hóa đơn và các khoản cần thu.'
              : 'Theo dõi tình hình nội trú và sử dụng giường bệnh.')
        }
      >
        <span className="today">
          <CalendarDays />
          {new Date().toLocaleDateString('vi-VN', {
            weekday: 'long',
            day: 'numeric',
            month: 'long',
            year: 'numeric',
          })}
        </span>
      </Title>
      <Metrics items={stats} />
      {!finance && !patient && (
        <div className="panels">
          <section className="card pad">
            <div className="row">
              <h2>Biến động nội trú</h2>
              <small>7 ngày gần nhất</small>
            </div>
            <div className="legend">
              <span>Nhập viện</span>
              <span>Ra viện</span>
            </div>
            <div className="bars">
              {days.map(([label, a, b]) => (
                <div key={label}>
                  <div
                    title={'Nhập viện: ' + a}
                    style={{ height: Math.max(2, (a / max) * 85) + '%' }}
                  >
                    <small>{a || ''}</small>
                  </div>
                  <div
                    title={'Ra viện: ' + b}
                    style={{ height: Math.max(2, (b / max) * 85) + '%' }}
                  >
                    <small>{b || ''}</small>
                  </div>
                  <span>{label}</span>
                </div>
              ))}
            </div>
          </section>
          <section className="card pad">
            <div className="row">
              <h2>Công suất giường</h2>
              <button className="icon" aria-label="Xem sơ đồ giường" onClick={() => go('beds')}>
                <ArrowUpRight />
              </button>
            </div>
            <div className="donutWrap">
              <div className="donut" style={{ '--val': (total ? (used / total) * 100 : 0) + '%' }}>
                <div>
                  <strong>{total ? Math.round((used / total) * 100) + '%' : '—'}</strong>
                  <small>Đang dùng</small>
                </div>
              </div>
              <div className="breakdown">
                {[
                  ['Đang dùng', used],
                  ['Còn trống', total - used],
                  ['Tạm ngưng', beds.length - total],
                ].map(([k, n]) => (
                  <div key={k}>
                    <span>{k}</span>
                    <b>{n}</b>
                  </div>
                ))}
              </div>
            </div>
            <div className="row line">
              <span>
                {departments.length} khoa · {beds.length} giường
              </span>
              <button className="link" onClick={() => go('reports')}>
                Xem báo cáo <ArrowUpRight />
              </button>
            </div>
          </section>
        </div>
      )}
      {finance ? (
        <Table
          search={false}
          heading="Hóa đơn gần đây"
          rows={invoices.slice(0, 6)}
          cols={[
            ['Hóa đơn', (r) => '#' + r.id],
            ['Bệnh nhân', 'fullName'],
            ['Tổng phí', (r) => money(r.total)],
            ['Thanh toán', (r) => (r.paidAt ? 'Đã thu' : 'Chưa thu')],
          ]}
        >
          <button className="link ml-auto" onClick={() => go('invoices')}>
            Xem tất cả <ArrowUpRight />
          </button>
        </Table>
      ) : (
        <Table
          search={false}
          heading="Đợt nhập viện gần đây"
          rows={admissions.slice(0, 5)}
          cols={[
            ['Mã đợt', (r) => '#' + r.id],
            ['Bệnh nhân', (r) => <b>{r.fullName}</b>],
            ['Ngày nhập viện', (r) => time(r.admittedAt)],
            ['Trạng thái', (r) => <StayTag row={r} />],
          ]}
          actions={(r) => (
            <button
              className="link"
              onClick={() => go(admin ? 'history/' + r.id : 'chart/' + r.id)}
            >
              {admin ? 'Nhật ký' : 'Hồ sơ'} <ArrowUpRight />
            </button>
          )}
        >
          <button className="link ml-auto" onClick={() => go('admissions')}>
            Xem tất cả <ArrowUpRight />
          </button>
        </Table>
      )}
    </>
  )
}
