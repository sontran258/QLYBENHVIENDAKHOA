import React, { useState } from 'react'
import { Pencil, ArrowLeft, Check, Archive, LogOut, ClipboardPlus } from 'lucide-react'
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
} from './ui'
import {
  go,
  field as F,
  pick,
  costFields,
  options,
  time,
  date,
  money,
  local,
  status,
  find,
  useData,
} from './api'
import { BillDetails, Range, usePeriod } from './Finance'
import { StayTag } from './Home'

export function Records() {
  const { version } = useApp(),
    records = useData('medical-records', version)
  return (
    <>
      <Title title="Bệnh án điện tử" sub="Mở một đợt nhập viện để xem hoặc lập bệnh án.">
        <button className="primary" onClick={() => go('admissions')}>
          <ClipboardPlus />
          Các đợt nhập viện
        </button>
      </Title>
      <Load state={records}>
        <Table
          rows={records.data || []}
          hint="Tìm tên, mã đợt, chẩn đoán…"
          cols={[
            ['Đợt', (r) => '#' + r.admissionId],
            ['Bệnh nhân', 'fullName'],
            ['Chẩn đoán', 'diagnosis'],
            ['Phiên bản', 'revision'],
            ['Cập nhật', (r) => time(r.modifiedAt)],
          ]}
          actions={(r) => (
            <button className="link" onClick={() => go('chart/' + r.admissionId)}>
              Xem hồ sơ
            </button>
          )}
        />
      </Load>
    </>
  )
}

function Medical({ row, stay }) {
  const { open, doctor, version } = useApp(),
    editable = doctor && !stay.dischargedAt,
    path = 'admissions/' + stay.id + '/'
  const log = useData(editable && !row ? path + 'audit' : null, version)
  const last = log.data?.at(-1)
  const revision = row?.revision || last?.revision || 0
  const reason = F('changeReason', 'Lý do thay đổi', 'text', { maxLength: 300, full: true })
  function form() {
    let initial = row ? { ...row, changeReason: '' } : {}
    if (!row && last) {
      const prev = JSON.parse(last.beforeJson || '{}')
      initial = {
        symptoms: prev.Symptoms,
        diagnosis: prev.Diagnosis,
        treatmentPlan: prev.TreatmentPlan,
        summary: prev.Summary,
      }
    }
    open({
      title: row ? 'Cập nhật bệnh án' : revision ? 'Khôi phục bệnh án' : 'Lập bệnh án',
      path: path + 'record',
      method: revision ? 'PUT' : 'POST',
      initial,
      fields: [
        F('symptoms', 'Triệu chứng', 'textarea'),
        F('diagnosis', 'Chẩn đoán', 'textarea'),
        F('treatmentPlan', 'Kế hoạch điều trị', 'textarea'),
        F('summary', 'Tổng kết ra viện', 'textarea', { optional: true }),
        reason,
      ],
      body: (v) => ({ ...v, revision }),
    })
  }
  return (
    <Load state={log}>
      <section className="card pad">
        <div className="row">
          <h2>{row ? 'Bệnh án · Phiên bản ' + revision : 'Bệnh án điện tử'}</h2>
          {editable && (
            <div className="actions">
              {row && (
                <button
                  className="danger"
                  onClick={() =>
                    open({
                      title: 'Thu hồi bệnh án',
                      danger: true,
                      path: path + 'record',
                      method: 'DELETE',
                      fields: [reason],
                      body: (v) => ({ ...v, revision }),
                      submit: 'Thu hồi',
                    })
                  }
                >
                  <Archive />
                  Thu hồi
                </button>
              )}
              <button className="primary" onClick={form}>
                <Pencil />
                {row ? 'Cập nhật' : revision ? 'Khôi phục' : 'Lập bệnh án'}
              </button>
            </div>
          )}
        </div>
        {row ? (
          <Details
            items={[
              ['Triệu chứng', row.symptoms],
              ['Chẩn đoán', row.diagnosis],
              ['Kế hoạch điều trị', row.treatmentPlan],
              ['Tổng kết ra viện', row.summary || 'Chưa tổng kết'],
              ['Cập nhật', time(row.modifiedAt) + ' · Nhân viên #' + row.modifiedBy],
              ['Lý do', row.changeReason],
            ]}
          />
        ) : (
          <Empty text={revision ? 'Bệnh án đã thu hồi' : 'Chưa có bệnh án'} />
        )}
      </section>
    </Load>
  )
}

function Services({ stay, lab }) {
  const { user, patient, doctor, role, open, confirm, version } = useApp()
  const path = 'admissions/' + stay.id + '/' + (lab ? 'lab-results' : 'treatments')
  const state = useData(path, version)
  const editable = !stay.dischargedAt && !patient && (!lab || doctor || role === 'Nurse')
  const name = lab ? 'kết quả xét nghiệm' : 'lần điều trị'
  function form(r) {
    open({
      title: (r ? 'Sửa ' : 'Thêm ') + name,
      initial: r,
      path: path + (r ? '/' + r.id : ''),
      method: r ? 'PUT' : 'POST',
      fields: [
        ...(lab
          ? [
              F('testName', 'Tên xét nghiệm', 'text', { maxLength: 120, full: true }),
              F('result', 'Kết quả', 'textarea', { maxLength: 1500 }),
            ]
          : [F('description', 'Nội dung điều trị, chăm sóc', 'textarea', { maxLength: 1500 })]),
        ...costFields,
      ],
    })
  }
  return (
    <Load state={state}>
      <Table
        rows={state.data || []}
        cols={[
          ['Thời điểm', (r) => time(r.createdAt)],
          ...(lab
            ? [
                ['Xét nghiệm', 'testName'],
                ['Kết quả', 'result'],
              ]
            : [['Nội dung', 'description']]),
          ['Chi phí', (r) => money(r.cost)],
          ['BHYT', (r) => (r.covered ? 'Có' : 'Không')],
          ['Người ghi', (r) => '#' + r.createdBy],
        ]}
        actions={
          editable
            ? (r) =>
                (doctor || user.id === r.createdBy) && (
                  <Edit
                    edit={() => form(r)}
                    remove={() =>
                      confirm(
                        'Xóa ' + name,
                        path + '/' + r.id,
                        'Xóa bản ghi #' + r.id + ' khỏi hồ sơ và ngừng tính khoản phí này?'
                      )
                    }
                  />
                )
            : null
        }
      >
        {editable && <Add onClick={() => form()}>Thêm {name}</Add>}
      </Table>
    </Load>
  )
}

export function Chart() {
  const { id, version, doctor, patient, tab, confirm, admissions } = useApp()
  const path = 'admissions/' + id + '/'
  const state = useData(path + 'record', version),
    data = state.data
  const stay = data?.admission
  const tabs = [
    ['record', 'Bệnh án'],
    ['care', 'Điều trị'],
    ['lab', 'Xét nghiệm'],
    ['schedule', 'Lịch phẫu thuật'],
    ...(doctor ? [['history', 'Lịch sử']] : []),
    ...((doctor || patient) && stay && !stay.dischargedAt ? [['bill', 'Tạm tính']] : []),
  ]
  const current = tabs.some(([k]) => k === tab) ? tab : 'record'
  const bill = useData(current === 'bill' ? path + 'fee-estimate' : null, version)
  return (
    <Load state={state}>
      {stay && (
        <>
          <button className="link" onClick={() => go('admissions')}>
            <ArrowLeft />
            Các đợt nhập viện
          </button>
          <Title
            title={stay.fullName}
            sub={'Đợt #' + id + ' · ' + stay.gender + ' · Sinh ngày ' + date(stay.birthDate)}
          >
            <StayTag row={stay} />
            <Print />
            {doctor && !stay.dischargedAt && (
              <button
                className="primary"
                onClick={() =>
                  confirm(
                    'Xác nhận ra viện',
                    path + 'discharge',
                    'Khóa hồ sơ, trả giường và lập hóa đơn cho ' +
                      stay.fullName +
                      '? Cần tổng kết bệnh án và xử lý hết lịch chờ.',
                    'POST',
                    null,
                    () => go('chart/' + id)
                  )
                }
              >
                <LogOut />
                Ra viện
              </button>
            )}
          </Title>
          <section className="card strip">
            {[
              ['Bác sĩ', stay.doctor],
              ['Phòng / giường', stay.ward + ' · ' + stay.bed],
              ['Nhập viện', time(stay.admittedAt)],
              ['Ra viện', time(stay.dischargedAt)],
            ].map(([k, v]) => (
              <div key={k}>
                <small>{k}</small>
                <b>{v}</b>
              </div>
            ))}
          </section>
          <Tabs items={tabs} value={current} onChange={(t) => go('chart/' + id + '/' + t)} />
          {current === 'record' && <Medical row={data.record} stay={stay} />}
          {['care', 'lab'].includes(current) && <Services stay={stay} lab={current === 'lab'} />}
          {current === 'schedule' && <Surgeries rows={data.surgeries} stay={stay} />}
          {current === 'history' && <HistoryLog stayId={id} />}
          {current === 'bill' && (
            <Load state={bill}>
              {bill.data && (
                <section className="card pad">
                  <h2>Tạm tính đến {time(bill.data.asOf)}</h2>
                  <BillDetails bill={bill.data} />
                </section>
              )}
            </Load>
          )}
        </>
      )}
    </Load>
  )
}

export function Schedule() {
  const { version } = useApp()
  const period = usePeriod(true),
    state = useData(period.error ? null : 'surgeries' + period.query, version)
  return (
    <>
      <Title
        title="Lịch phẫu thuật và thủ thuật"
        sub="Theo dõi lịch theo khoảng thời gian và trạng thái."
      />
      <Range period={period} />
      {!period.error && (
        <Load state={state}>
          <Surgeries rows={state.data || []} />
        </Load>
      )}
    </>
  )
}
function Surgeries({ rows, stay }) {
  const { doctor, open, confirm, admissions } = useApp(),
    [filter, set] = useState('')
  const active = admissions.filter((a) => !a.dischargedAt)
  function form(row) {
    const start = local(Date.now() + 3600000),
      end = local(Date.now() + 7200000)
    const initial = row
      ? { ...row, startsAt: local(row.startsAt), endsAt: local(row.endsAt) }
      : { kind: 'Surgery', startsAt: start, endsAt: end }
    const fixed = stay?.id || row?.admissionId
    open({
      title: row ? 'Cập nhật lịch' : 'Đặt lịch mới',
      method: row ? 'PUT' : 'POST',
      initial,
      path: fixed
        ? 'admissions/' + fixed + '/surgeries' + (row ? '/' + row.id : '')
        : (v) => 'admissions/' + v.admissionId + '/surgeries',
      fields: [
        ...(!fixed
          ? [
              pick(
                'admissionId',
                'Đợt nhập viện',
                options(active, (a) => '#' + a.id + ' · ' + a.fullName),
                { full: true, numeric: true }
              ),
            ]
          : []),
        pick('kind', 'Loại', [
          ['Surgery', 'Phẫu thuật'],
          ['Procedure', 'Thủ thuật'],
        ]),
        F('room', 'Phòng thực hiện', 'text', { maxLength: 60 }),
        F('name', 'Tên dịch vụ', 'text', { maxLength: 150, full: true }),
        F('startsAt', 'Bắt đầu', 'datetime-local'),
        F('endsAt', 'Kết thúc', 'datetime-local'),
        ...costFields,
      ],
      body: ({ admissionId, ...v }) => {
        if (v.startsAt >= v.endsAt) throw Error('Giờ kết thúc phải sau giờ bắt đầu.')
        return v
      },
    })
  }
  const list = rows
    .filter((r) => !filter || r.status === filter)
    .map((r) => ({ ...r, patient: find(admissions, r.admissionId, 'fullName') }))
  return (
    <Table
      rows={list}
      cols={[
        [
          'Thời gian',
          (r) => (
            <>
              {time(r.startsAt)}
              <small>đến {time(r.endsAt)}</small>
            </>
          ),
        ],
        ...(!stay
          ? [
              [
                'Bệnh nhân',
                (r) => (
                  <button
                    className="link"
                    onClick={() => go('chart/' + r.admissionId + '/schedule')}
                  >
                    {r.patient}
                  </button>
                ),
              ],
            ]
          : []),
        [
          'Dịch vụ',
          (r) => (
            <>
              {r.name}
              <small>
                {r.kind === 'Procedure' ? 'Thủ thuật' : 'Phẫu thuật'} · {money(r.cost)}
                {r.covered ? ' · BHYT' : ''}
              </small>
            </>
          ),
        ],
        ['Phòng', 'room'],
        [
          'Trạng thái',
          (r) => (
            <Tag tone={{ Scheduled: 'blue', Completed: 'green', Cancelled: 'gray' }[r.status]}>
              {status[r.status]}
            </Tag>
          ),
        ],
      ]}
      actions={
        doctor
          ? (r) => {
              const path = 'admissions/' + r.admissionId + '/surgeries/' + r.id
              return (
                r.status === 'Scheduled' && (
                  <>
                    <button
                      className="link"
                      onClick={() =>
                        confirm(
                          'Hoàn thành dịch vụ',
                          path,
                          'Xác nhận đã thực hiện ' + r.name + '?',
                          'PATCH',
                          { status: 'Completed' }
                        )
                      }
                    >
                      <Check />
                      Hoàn thành
                    </button>
                    <Edit
                      edit={() => form(r)}
                      label="Hủy lịch"
                      remove={() =>
                        confirm(
                          'Hủy lịch',
                          path,
                          'Hủy lịch ' + r.name + ' lúc ' + time(r.startsAt) + '?'
                        )
                      }
                    />
                  </>
                )
              )
            }
          : null
      }
    >
      <Filter all="Mọi trạng thái" items={Object.entries(status)} value={filter} onChange={set} />
      {doctor && !stay?.dischargedAt && active.length > 0 && (
        <Add onClick={() => form()}>Đặt lịch</Add>
      )}
    </Table>
  )
}

const labels = {
  Symptoms: 'Triệu chứng',
  Diagnosis: 'Chẩn đoán',
  TreatmentPlan: 'Điều trị',
  Summary: 'Tổng kết',
  IsDeleted: 'Đã thu hồi',
  Id: 'Mã',
  AdmissionId: 'Đợt',
  DoctorId: 'Bác sĩ',
  Kind: 'Loại',
  Name: 'Tên',
  Room: 'Phòng',
  StartsAt: 'Bắt đầu',
  EndsAt: 'Kết thúc',
  Status: 'Trạng thái',
  Cost: 'Giá',
  Covered: 'BHYT',
  UpdatedBy: 'Người cập nhật',
  UpdatedAt: 'Cập nhật',
  TestName: 'Tên xét nghiệm',
  Result: 'Kết quả',
  Description: 'Nội dung',
  CreatedBy: 'Người tạo',
  CreatedAt: 'Ngày tạo',
  IssuedAt: 'Ngày lập',
  BedDays: 'Ngày giường',
  BedCost: 'Tiền giường',
  TreatmentCost: 'Điều trị',
  LabCost: 'Xét nghiệm',
  SurgeryCost: 'Phẫu thuật',
  EligibleCost: 'Phí thuộc BHYT',
  InsuranceAmount: 'BHYT chi trả',
  Total: 'Tổng phí',
  PatientDue: 'Người bệnh trả',
  PaidAt: 'Ngày thu',
  PaidBy: 'Người thu',
  CoveragePercent: 'Mức hưởng (%)',
  Note: 'Ghi chú',
}
const vi = {
  ...status,
  Update: 'Sửa',
  Delete: 'Xóa',
  Cancel: 'Hủy',
  Invoice: 'Hóa đơn',
  Treatment: 'Điều trị',
  LabResult: 'Xét nghiệm',
  Surgery: 'Phẫu thuật',
  Procedure: 'Thủ thuật',
}
function Snapshot({ json }) {
  if (!json) return <p>Chưa có dữ liệu</p>
  const values = JSON.parse(json)
  return (
    <Details
      items={Object.entries(values).map(([k, v]) => [
        labels[k] || k,
        typeof v === 'boolean'
          ? v
            ? 'Có'
            : 'Không'
          : v && k.endsWith('At')
            ? time(v)
            : ['Kind', 'Status'].includes(k)
              ? vi[v] || v
              : v,
      ])}
    />
  )
}
export function HistoryLog({ stayId, invoice = false }) {
  const { version, open, admin } = useApp(),
    [tab, set] = useState(invoice ? 'invoice-history' : 'audit')
  const log = useData(stayId ? 'admissions/' + stayId + '/' + tab : null, version)
  if (!stayId) return <Empty text="Chọn đợt nhập viện để xem nhật ký" />
  return (
    <>
      <Load state={log}>
        <Table
          rows={log.data || []}
          cols={[
            ['Thời điểm', (r) => time(r.changedAt)],
            ['Người sửa', (r) => '#' + r.actorId],
            [
              'Thay đổi',
              (r) =>
                r.revision
                  ? 'Phiên bản ' + r.revision + ' · ' + r.reason
                  : (vi[r.entity] || r.entity) +
                    ' #' +
                    r.entityId +
                    ' · ' +
                    (vi[r.actionName] || r.actionName),
            ],
          ]}
          actions={(r) => (
            <button
              className="link"
              onClick={() =>
                open({
                  title: 'Chi tiết thay đổi',
                  content: (
                    <>
                      <h3>Trước thay đổi</h3>
                      <Snapshot json={r.beforeJson} />
                      {r.afterJson && (
                        <>
                          <h3>Sau thay đổi</h3>
                          <Snapshot json={r.afterJson} />
                        </>
                      )}
                    </>
                  ),
                })
              }
            >
              Chi tiết
            </button>
          )}
        >
          {!invoice && (
            <Filter
              all="Chọn nhật ký"
              items={[
                ['audit', 'Bệnh án'],
                ['changes', 'Dịch vụ'],
                ...(admin ? [['invoice-history', 'Hóa đơn']] : []),
              ]}
              value={tab}
              onChange={(v) => set(v || 'audit')}
            />
          )}
        </Table>
      </Load>
    </>
  )
}
export function HistoryPage() {
  const { admissions, id } = useApp()
  return (
    <>
      <Title title="Nhật ký thay đổi" sub="Tra cứu lịch sử theo đợt nhập viện." />
      <div className="card tools">
        <Filter
          all="Chọn đợt nhập viện"
          items={options(
            admissions,
            (a) => '#' + a.id + ' · ' + a.fullName + ' · ' + time(a.admittedAt)
          )}
          value={id || ''}
          onChange={(v) => go('history/' + v)}
        />
      </div>
      <HistoryLog stayId={id} />
    </>
  )
}
