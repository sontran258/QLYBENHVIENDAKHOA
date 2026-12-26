import React, { useState } from 'react'
import { History } from 'lucide-react'
import {
  Table,
  Title,
  Tag,
  Edit,
  Add,
  Load,
  Filter,
  Details,
  Empty,
  Print,
  useApp,
  Tabs,
  ErrorBox,
} from './ui'
import { go, field as F, time, money, local, sum, useData } from './api'
import { HistoryLog } from './Clinical'

export function BillDetails({ bill: b }) {
  return (
    <>
      <Details
        items={[
          ['Giường bệnh · ' + b.bedDays + ' ngày', money(b.bedCost)],
          ['Điều trị', money(b.treatmentCost)],
          ['Xét nghiệm', money(b.labCost)],
          ['Phẫu thuật và thủ thuật', money(b.surgeryCost)],
          ['Tổng viện phí', money(b.total)],
          ['Chi phí thuộc phạm vi BHYT', money(b.eligibleCost)],
          ['Bảo hiểm chi trả', money(b.insuranceAmount)],
          ...(b.note ? [['Ghi chú', b.note]] : []),
        ]}
      />
      <div className="balance row">
        <b>Người bệnh chi trả</b>
        <h2>{money(b.patientDue)}</h2>
      </div>
    </>
  )
}
export function Invoices() {
  const { open, confirm, finance, invoices, id } = useApp(),
    [state, filter] = useState(''),
    [stay, set] = useState(id || '')
  const rows = invoices.filter((r) => !state || !!r.paidAt === (state === 'paid'))
  function view(r) {
    open({
      title: 'Hóa đơn #' + r.id,
      content: (
        <>
          <div className="row">
            <b>{r.fullName}</b>
            <button type="button" onClick={() => window.print()}>
              In hóa đơn
            </button>
          </div>
          <p>
            Đợt #{r.admissionId} · Lập lúc {time(r.issuedAt)}
          </p>
          <p>
            Thẻ BHYT: {r.insuranceNumber || '—'} · Mức hưởng: {r.coveragePercent}%
          </p>
          <BillDetails bill={r} />
          <p>{r.paidAt ? 'Đã thanh toán lúc ' + time(r.paidAt) : 'Chưa thanh toán'}</p>
        </>
      ),
    })
  }
  function issue() {
    open({
      title: 'Lập lại hóa đơn',
      path: 'invoices',
      fields: [F('admissionId', 'Mã đợt đã ra viện', 'number', { min: 1 })],
      initial: { admissionId: stay },
      content: <p>Chỉ lập lại hóa đơn đã hủy. Số tiền được tính theo hồ sơ khi ra viện.</p>,
    })
  }
  return (
    <>
      <Title
        title="Hóa đơn viện phí"
        sub={
          invoices.length +
          ' hóa đơn · Chưa thu ' +
          money(
            sum(
              invoices.filter((r) => !r.paidAt),
              'patientDue'
            )
          )
        }
      >
        {finance && <Add onClick={issue}>Lập lại hóa đơn</Add>}
      </Title>
      <Table
        rows={rows}
        cols={[
          ['Hóa đơn', (r) => '#' + r.id],
          [
            'Bệnh nhân',
            (r) => (
              <>
                <b>{r.fullName}</b>
                <small>Đợt #{r.admissionId}</small>
              </>
            ),
          ],
          ['Ngày lập', (r) => time(r.issuedAt)],
          ['Tổng phí', (r) => money(r.total)],
          ['BHYT', (r) => money(r.insuranceAmount)],
          ['Người bệnh trả', (r) => <b>{money(r.patientDue)}</b>],
          ['Trạng thái', (r) => (r.paidAt ? <Tag>Đã thu</Tag> : <Tag tone="orange">Chưa thu</Tag>)],
        ]}
        actions={(r) => {
          const path = 'invoices/' + r.id
          return (
            <>
              <button className="link" onClick={() => view(r)}>
                Chi tiết
              </button>
              {finance && (
                <button
                  className="icon"
                  aria-label="Lịch sử hóa đơn"
                  title="Lịch sử hóa đơn"
                  onClick={() => set(r.admissionId)}
                >
                  <History />
                </button>
              )}
              {finance && !r.paidAt && (
                <>
                  <button
                    className="link"
                    onClick={() =>
                      confirm(
                        'Xác nhận thanh toán',
                        path + '/pay',
                        'Đã thu đủ ' +
                          money(r.patientDue) +
                          ' từ ' +
                          r.fullName +
                          ' cho hóa đơn #' +
                          r.id +
                          '? Sau khi thu, hóa đơn sẽ bị khóa.',
                        'POST'
                      )
                    }
                  >
                    Thu tiền
                  </button>
                  <Edit
                    edit={() =>
                      open({
                        title: 'Điều chỉnh hóa đơn #' + r.id,
                        method: 'PUT',
                        path,
                        initial: { coveragePercent: r.coveragePercent },
                        fields: [
                          F('coveragePercent', 'Mức hưởng BHYT (%)', 'number', {
                            max: 100,
                            full: true,
                          }),
                          F('note', 'Lý do điều chỉnh', 'textarea', { maxLength: 300 }),
                        ],
                      })
                    }
                    label="Hủy hóa đơn"
                    remove={() =>
                      confirm(
                        'Hủy hóa đơn',
                        path,
                        'Hủy hóa đơn #' +
                          r.id +
                          ' của ' +
                          r.fullName +
                          '? Dùng mã đợt #' +
                          r.admissionId +
                          ' để lập lại.',
                        'DELETE',
                        null,
                        () => go('invoices/' + r.admissionId)
                      )
                    }
                  />
                </>
              )}
            </>
          )
        }}
      >
        <Filter
          value={state}
          onChange={filter}
          items={[
            ['unpaid', 'Chưa thu'],
            ['paid', 'Đã thu'],
          ]}
          all="Mọi trạng thái"
        />
      </Table>
      {finance && (
        <>
          <div className="tools card">
            <h2>Lịch sử hóa đơn</h2>
            <input
              style={{ maxWidth: 230 }}
              type="number"
              min="1"
              value={stay}
              placeholder="Nhập mã đợt nhập viện"
              onChange={(e) => set(e.target.value)}
            />
          </div>
          {Number(stay) > 0 && <HistoryLog invoice stayId={Number(stay)} />}
        </>
      )}
    </>
  )
}
export function usePeriod(future = false) {
  const [from, setFrom] = useState(local(Date.now() - 29 * 86400000).slice(0, 10)),
    [to, setTo] = useState(local(Date.now() + (future ? 30 : 0) * 86400000).slice(0, 10))
  const error =
    !from || !to || from > to || new Date(to) - new Date(from) > 365 * 86400000
      ? 'Chọn khoảng thời gian hợp lệ, tối đa 366 ngày.'
      : ''
  const query = error
    ? ''
    : '?from=' +
      new Date(from + 'T00:00:00').toISOString() +
      '&to=' +
      new Date(+new Date(to + 'T00:00:00') + 86400000).toISOString()
  return { from, to, setFrom, setTo, error, query }
}
export function Range({ period: p }) {
  return (
    <div className="card tools range">
      <label>
        Từ ngày
        <input type="date" value={p.from} onChange={(e) => p.setFrom(e.target.value)} />
      </label>
      <label>
        Đến ngày
        <input type="date" value={p.to} onChange={(e) => p.setTo(e.target.value)} />
      </label>
      <ErrorBox text={p.error} />
    </div>
  )
}
export function Reports() {
  const { version, admin, finance } = useApp(),
    [tab, set] = useState(finance ? 'costs' : 'occupancy')
  const costs = tab === 'costs',
    period = usePeriod()
  const s = useData(
    costs && period.error ? null : 'reports/' + tab + (costs ? period.query : ''),
    version
  )
  const rows = s.data || [],
    total = sum(rows, 'activeBeds'),
    used = sum(rows, 'occupiedBeds')
  return (
    <>
      <Title
        title="Báo cáo bệnh viện"
        sub={
          costs
            ? 'Tổng hợp theo ngày lập hóa đơn'
            : 'Tình hình sử dụng giường tại thời điểm tải dữ liệu'
        }
      >
        <Print />
      </Title>
      {admin && (
        <Tabs
          value={tab}
          onChange={set}
          items={[
            ['occupancy', 'Công suất giường'],
            ['costs', 'Chi phí điều trị'],
          ]}
        />
      )}
      {costs && <Range period={period} />}
      <Load state={s}>
        {(!costs || !period.error) && (
          <>
            <div className="card strip">
              {(costs
                ? [
                    ['Tổng chi phí', money(sum(rows, 'total'))],
                    ['Bảo hiểm chi trả', money(sum(rows, 'insuranceAmount'))],
                    ['Người bệnh chịu', money(sum(rows, 'patientDue'))],
                    ['Chưa thu', money(sum(rows, 'outstanding'))],
                  ]
                : [
                    ['Giường hoạt động', total],
                    ['Đang sử dụng', used],
                    ['Giường trống', total - used],
                    ['Công suất chung', total ? ((100 * used) / total).toFixed(1) + '%' : '—'],
                  ]
              ).map(([k, v]) => (
                <div key={k}>
                  <small>{k}</small>
                  <b>{v}</b>
                </div>
              ))}
            </div>
            {costs ? (
              <Table
                key="costs"
                rows={rows}
                cols={[
                  ['Khoa', 'department'],
                  ['Số hóa đơn', 'invoiceCount'],
                  ...[
                    ['Giường', 'bedCost'],
                    ['Điều trị', 'treatmentCost'],
                    ['Xét nghiệm', 'labCost'],
                    ['Phẫu thuật', 'surgeryCost'],
                    ['Tổng phí', 'total'],
                    ['BHYT', 'insuranceAmount'],
                    ['Người bệnh trả', 'patientDue'],
                    ['Chưa thu', 'outstanding'],
                  ].map(([label, k]) => [label, (r) => money(r[k])]),
                ]}
              />
            ) : (
              <Table
                key="occupancy"
                rows={rows}
                cols={[
                  ['Khoa', 'department'],
                  ['Phòng', 'ward'],
                  ['Hoạt động', 'activeBeds'],
                  ['Đang dùng', 'occupiedBeds'],
                  ['Còn trống', 'availableBeds'],
                  [
                    'Công suất',
                    (r) =>
                      r.occupancyPercent == null ? (
                        '—'
                      ) : (
                        <div className="actions">
                          <progress max={100} value={r.occupancyPercent} />
                          {r.occupancyPercent}%
                        </div>
                      ),
                  ],
                ]}
              />
            )}
          </>
        )}
      </Load>
    </>
  )
}
