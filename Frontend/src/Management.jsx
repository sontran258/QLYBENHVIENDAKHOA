import React, { useState } from 'react'
import { BedDouble, ClipboardPlus, List, LayoutGrid } from 'lucide-react'
import {
  field as F,
  pick,
  options,
  find,
  time,
  date,
  local,
  money,
  go,
  matches,
  staffRoles,
  roles,
  useData,
} from './api'
import { Table, Title, Tag, Edit, Add, Load, SearchBox, Empty, Filter, useApp } from './ui'
import { StayTag } from './Home'

const ID = ['Mã', (r) => '#' + r.id]
const loginFields = [
  F('username', 'Tên đăng nhập', 'text', {
    pattern: '[a-zA-Z0-9._\\-]{3,50}',
    help: '3–50 ký tự, không dấu, không khoảng trắng',
  }),
  F('password', 'Mật khẩu', 'password', {
    minLength: 12,
    maxLength: 128,
    help: 'Ít nhất 12 ký tự',
  }),
]
const deptChoice = (list, props = {}) =>
  pick(
    'departmentId',
    'Khoa',
    options(list, (d) => d.name),
    { numeric: true, ...props }
  )
export function Facilities() {
  const { admin, page, departments, wards, beds, open, confirm } = useApp()
  const isWard = page === 'wards',
    name = isWard ? 'phòng bệnh' : 'khoa',
    rows = isWard ? wards : departments
  function form(row) {
    open({
      title: (row ? 'Đổi tên ' : 'Thêm ') + name,
      initial: row,
      method: row ? 'PUT' : 'POST',
      path: page + (row ? '/' + row.id : ''),
      fields: [
        ...(isWard && !row ? [deptChoice(departments)] : []),
        F('name', 'Tên ' + name, 'text', { maxLength: 100 }),
      ],
    })
  }
  return (
    <>
      <Title title={isWard ? 'Phòng bệnh' : 'Khoa chuyên môn'} sub={rows.length + ' ' + name}>
        {admin && <Add onClick={() => form()}>Thêm {name}</Add>}
      </Title>
      <Table
        rows={rows}
        cols={[
          ID,
          ['Tên ' + name, (r) => <b>{r.name}</b>],
          ...(isWard
            ? [
                ['Khoa', (r) => find(departments, r.departmentId)],
                ['Số giường', (r) => beds.filter((b) => b.wardId === r.id).length],
              ]
            : [
                ['Số phòng', (r) => wards.filter((w) => w.departmentId === r.id).length],
                ['Số giường', (r) => beds.filter((b) => b.departmentId === r.id).length],
              ]),
        ]}
        actions={(r) => (
          <>
            <button
              className="link"
              onClick={() => go('beds/' + (isWard ? 'room' : 'dept') + '/' + r.id)}
            >
              Giường bệnh
            </button>
            {admin && (
              <Edit
                edit={() => form(r)}
                remove={() =>
                  confirm(
                    'Xóa ' + name,
                    page + '/' + r.id,
                    'Bạn muốn xóa ' + r.name + '? Chỉ xóa được khi không còn dữ liệu liên kết.'
                  )
                }
              />
            )}
          </>
        )}
      />
    </>
  )
}
export function Beds() {
  const { beds, wards, departments, admin, open, confirm, tab } = useApp()
  const [q, setQ] = useState(''),
    [state, setState] = useState(location.hash.endsWith('/free') ? 'free' : ''),
    [list, toggle] = useState(false)
  const scope = location.hash.split('/')[2]
  const [dept, setDept] = useState(scope === 'dept' ? tab : ''),
    [room, setRoom] = useState(scope === 'room' ? tab : '')
  function form(r) {
    open({
      title: r ? 'Cập nhật giường ' + r.code : 'Thêm giường bệnh',
      initial: r || { wardId: room },
      path: 'beds' + (r ? '/' + r.id : ''),
      method: r ? 'PUT' : 'POST',
      fields: [
        ...(!r
          ? [
              pick(
                'wardId',
                'Phòng bệnh',
                options(wards, (w) => find(departments, w.departmentId) + ' · ' + w.name),
                { numeric: true, full: true }
              ),
            ]
          : []),
        F('code', 'Mã giường', 'text', { maxLength: 40 }),
        F('dailyRate', 'Giá mỗi ngày (đồng)', 'number', { max: 1e9 }),
        ...(r ? [F('isActive', 'Đang hoạt động', 'checkbox')] : []),
      ],
    })
  }
  const tag = (r) => (!r.isActive ? 'off' : r.occupied ? 'busy' : 'free')
  const badge = (r) => (
    <Tag tone={{ off: 'gray', busy: 'blue', free: 'green' }[tag(r)]}>
      {{ off: 'Tạm ngưng', busy: 'Đang dùng', free: 'Còn trống' }[tag(r)]}
    </Tag>
  )
  const actions = (r) => (
    <>
      {admin && (
        <>
          <Edit
            edit={() => form(r)}
            remove={() =>
              confirm(
                'Xóa giường bệnh',
                'beds/' + r.id,
                'Xóa giường ' + r.code + '? Giường có lịch sử sử dụng chỉ có thể tạm ngưng.'
              )
            }
          />
          {tag(r) === 'free' && (
            <button
              title="Nhập viện"
              aria-label="Nhập viện"
              className="icon"
              onClick={() => go('admissions/bed/' + r.id)}
            >
              <ClipboardPlus />
            </button>
          )}
        </>
      )}
    </>
  )
  const rows = beds.filter(
    (b) =>
      (!state || state === tag(b)) &&
      (!dept || b.departmentId == dept) &&
      (!room || b.wardId == room) &&
      matches({ ...b, room: find(wards, b.wardId) }, q)
  )
  return (
    <>
      <Title
        title="Giường bệnh"
        sub={
          beds.filter((b) => tag(b) === 'free').length +
          ' giường trống trên tổng số ' +
          beds.length +
          ' giường'
        }
      >
        {admin && <Add onClick={() => form()}>Thêm giường bệnh</Add>}
      </Title>
      <div className="card tools">
        <SearchBox q={q} setQ={setQ} hint="Tìm mã giường, phòng…" />
        <Filter
          all="Tất cả khoa"
          value={dept}
          items={options(departments, (d) => d.name)}
          onChange={(v) => {
            setDept(v)
            setRoom('')
          }}
        />
        <Filter
          all="Tất cả phòng"
          value={room}
          items={options(
            wards.filter((w) => !dept || w.departmentId == dept),
            (w) => w.name
          )}
          onChange={setRoom}
        />
        <Filter
          all="Mọi trạng thái"
          value={state}
          items={[
            ['free', 'Còn trống'],
            ['busy', 'Đang dùng'],
            ['off', 'Tạm ngưng'],
          ]}
          onChange={setState}
        />
        <button
          className="icon"
          title={list ? 'Xem sơ đồ' : 'Xem danh sách'}
          onClick={() => toggle(!list)}
        >
          {list ? <LayoutGrid /> : <List />}
        </button>
      </div>
      {list ? (
        <Table
          rows={rows}
          search={false}
          cols={[
            ['Giường', 'code'],
            ['Phòng', (r) => find(wards, r.wardId)],
            ['Khoa', (r) => find(departments, r.departmentId)],
            ['Đơn giá', (r) => money(r.dailyRate)],
            ['Trạng thái', badge],
          ]}
          actions={admin ? actions : null}
        />
      ) : rows.length ? (
        wards.map((w) => {
          const subset = rows.filter((b) => b.wardId === w.id)
          return subset.length ? (
            <section key={w.id} className="card pad">
              <div className="row">
                <h2>{w.name}</h2>
                <small>{find(departments, w.departmentId)}</small>
              </div>
              <div className="bedGrid">
                {subset.map((r) => (
                  <div className={'bed ' + tag(r)} key={r.id}>
                    <div className="row">
                      <BedDouble />
                      {badge(r)}
                    </div>
                    <h2>{r.code}</h2>
                    <span>{money(r.dailyRate)} / ngày</span>
                    {admin && <div className="actions">{actions(r)}</div>}
                  </div>
                ))}
              </div>
            </section>
          ) : null
        })
      ) : (
        <Empty text="Không có giường phù hợp" />
      )}
    </>
  )
}
export function Staff() {
  const { admin, doctors, departments, open, confirm, version } = useApp()
  const [role, filter] = useState('')
  const data = useData(admin ? 'staff' : 'nurses', version)
  function form(r) {
    open({
      title: r ? 'Cập nhật nhân viên' : 'Thêm nhân viên',
      path: 'staff' + (r ? '/' + r.id : ''),
      method: r ? 'PUT' : 'POST',
      initial: r || { role },
      fields: [
        F('fullName', 'Họ và tên', 'text', { full: true, maxLength: 120 }),
        ...(!r ? [pick('role', 'Vai trò', staffRoles), ...loginFields] : []),
        deptChoice(departments, { when: (v) => v.role !== 'Accountant' }),
      ],
    })
  }
  const rows = admin
    ? data.data || []
    : [...doctors.map((r) => ({ ...r, role: 'Doctor' })), ...(data.data || [])]
  return (
    <>
      <Title title="Nhân viên bệnh viện">
        {admin && <Add onClick={() => form()}>Thêm nhân viên</Add>}
      </Title>
      <Load state={data}>
        <Table
          rows={rows.filter((r) => !role || role === r.role)}
          cols={[
            ID,
            ['Họ và tên', (r) => <b>{r.fullName}</b>],
            ...(admin ? [['Tên đăng nhập', 'username']] : []),
            ['Vai trò', (r) => <Tag tone="blue">{roles[r.role]}</Tag>],
            ['Khoa', (r) => (r.departmentId ? find(departments, r.departmentId) : '—')],
          ]}
          actions={
            admin
              ? (r) => (
                  <Edit
                    edit={() => form(r)}
                    remove={() =>
                      confirm(
                        'Vô hiệu hóa nhân viên',
                        'staff/' + r.id,
                        'Khóa tài khoản của ' + r.fullName + '?'
                      )
                    }
                    label="Vô hiệu hóa"
                  />
                )
              : null
          }
        >
          <Filter
            all="Tất cả vai trò"
            items={admin ? staffRoles : staffRoles.slice(0, 3)}
            value={role}
            onChange={filter}
          />
        </Table>
      </Load>
    </>
  )
}
export function Patients() {
  const { patients, admin, patient, admissions, open, confirm } = useApp()
  function form(r) {
    open({
      title: r ? 'Cập nhật bệnh nhân' : 'Đăng ký bệnh nhân',
      path: 'patients' + (r ? '/' + r.id : ''),
      method: r ? 'PUT' : 'POST',
      initial: r ? { ...r, birthDate: r.birthDate.slice(0, 10) } : { coveragePercent: 0 },
      fields: [
        F('fullName', 'Họ và tên', 'text', { maxLength: 120 }),
        F('birthDate', 'Ngày sinh', 'date', {
          min: '1900-01-01',
          max: local(Date.now()).slice(0, 10),
        }),
        pick('gender', 'Giới tính', [
          ['Nam', 'Nam'],
          ['Nữ', 'Nữ'],
          ['Khác', 'Khác'],
        ]),
        F('phone', 'Điện thoại', 'tel', { optional: true, pattern: '[+0-9]{8,20}' }),
        F('insuranceNumber', 'Số thẻ BHYT', 'text', {
          optional: true,
          pattern: '[A-Za-z0-9]{5,30}',
        }),
        F('coveragePercent', 'Mức hưởng BHYT (%)', 'number', { max: 100 }),
        ...(!r ? loginFields : []),
      ],
      body: (v) => {
        if (v.coveragePercent && !v.insuranceNumber) throw Error('Vui lòng nhập số thẻ BHYT.')
        return v
      },
    })
  }
  return (
    <>
      <Title
        title={patient ? 'Thông tin của tôi' : 'Bệnh nhân'}
        sub={patient ? 'Thông tin cá nhân và bảo hiểm y tế' : patients.length + ' hồ sơ bệnh nhân'}
      >
        {admin && <Add onClick={() => form()}>Đăng ký bệnh nhân</Add>}
      </Title>
      <Table
        rows={patients}
        hint="Tìm tên, mã, điện thoại…"
        cols={[
          ID,
          ['Họ và tên', (r) => <b>{r.fullName}</b>],
          ['Ngày sinh', (r) => date(r.birthDate)],
          ['Giới tính', 'gender'],
          ['Điện thoại', 'phone'],
          [
            'Bảo hiểm y tế',
            (r) => (r.insuranceNumber ? r.insuranceNumber + ' · ' + r.coveragePercent + '%' : '—'),
          ],
        ]}
        actions={(r) => (
          <>
            <button className="link" onClick={() => go('admissions/' + r.id)}>
              Lịch sử
            </button>
            {admin && (
              <>
                {!admissions.some((a) => a.patientId === r.id && !a.dischargedAt) && (
                  <button className="link" onClick={() => go('admissions/patient/' + r.id)}>
                    Nhập viện
                  </button>
                )}
                <Edit
                  edit={() => form(r)}
                  remove={() =>
                    confirm(
                      'Vô hiệu hóa bệnh nhân',
                      'patients/' + r.id,
                      'Ẩn hồ sơ và khóa tài khoản của ' + r.fullName + '?'
                    )
                  }
                  label="Vô hiệu hóa"
                />
              </>
            )}
          </>
        )}
      />
    </>
  )
}
export function Admissions() {
  const {
    admissions,
    patients,
    beds,
    freeBeds,
    departments,
    wards,
    doctors,
    patient,
    admin,
    open,
    confirm,
    id,
    tab,
    version,
  } = useApp()
  const [state, filter] = useState(''),
    scope = location.hash.split('/')[2]
  const history = useData(id ? 'patients/' + id + '/admissions' : null, version)
  function form(r) {
    const pid = r?.patientId || id || (scope === 'patient' ? Number(tab) : null)
    const bed = r?.bedId || (scope === 'bed' ? Number(tab) : null)
    const current = beds.find((b) => b.id === bed)
    const available =
      r && current ? [current, ...freeBeds.filter((b) => b.id !== current.id)] : freeBeds
    open({
      title: r ? 'Sửa đợt nhập viện #' + r.id : 'Tiếp nhận nhập viện',
      content: r ? (
        <p>{r.fullName} · Chỉ sửa được khi chưa phát sinh dữ liệu điều trị.</p>
      ) : (
        <p>Chọn bác sĩ và giường còn trống trong cùng khoa.</p>
      ),
      initial: {
        patientId: pid,
        bedId: bed,
        doctorId: r?.doctorId,
        departmentId: current?.departmentId,
        wardId: current?.wardId,
      },
      path: 'admissions' + (r ? '/' + r.id : ''),
      method: r ? 'PUT' : 'POST',
      fields: [
        ...(!r
          ? [
              pick(
                'patientId',
                'Bệnh nhân',
                options(
                  patients.filter(
                    (p) => !admissions.some((a) => a.patientId === p.id && !a.dischargedAt)
                  ),
                  (p) => p.fullName + ' · #' + p.id + ' · ' + date(p.birthDate)
                ),
                { numeric: true, full: true }
              ),
            ]
          : []),
        deptChoice(departments, { reset: { wardId: '', doctorId: '', bedId: '' } }),
        pick(
          'doctorId',
          'Bác sĩ phụ trách',
          (v) =>
            options(
              doctors.filter((d) => d.departmentId == v.departmentId),
              (d) => d.fullName
            ),
          { numeric: true }
        ),
        pick(
          'wardId',
          'Phòng bệnh',
          (v) =>
            options(
              wards.filter((w) => w.departmentId == v.departmentId),
              (w) => w.name
            ),
          { reset: { bedId: '' } }
        ),
        pick(
          'bedId',
          'Giường bệnh',
          (v) =>
            options(
              available.filter((b) => b.wardId == v.wardId),
              (b) => b.code + ' · ' + money(b.dailyRate) + '/ngày'
            ),
          { numeric: true }
        ),
      ],
      body: ({ wardId, departmentId, ...values }) => values,
      after: () => go('admissions'),
    })
  }
  React.useEffect(() => {
    if (admin && ['patient', 'bed'].includes(scope)) form()
  }, [])
  const rows = (id ? history.data || [] : admissions).filter(
    (r) => !state || (state === 'open') === !r.dischargedAt
  )
  return (
    <>
      <Title
        title={
          id
            ? 'Lịch sử · ' + find(patients, id, 'fullName')
            : patient
              ? 'Lịch sử nhập viện'
              : 'Quản lý nhập viện'
        }
        sub="Theo dõi từng đợt điều trị nội trú"
      >
        {!!id && <button onClick={() => go('admissions')}>Tất cả đợt</button>}
        {admin && <Add onClick={() => form()}>Nhập viện</Add>}
      </Title>
      <Load state={history}>
        <Table
          rows={rows}
          cols={[
            ID,
            ['Bệnh nhân', (r) => <b>{r.fullName}</b>],
            ['Bác sĩ', (r) => find(doctors, r.doctorId, 'fullName')],
            ['Giường', (r) => find(beds, r.bedId, 'code')],
            ['Nhập viện', (r) => time(r.admittedAt)],
            ['Ra viện', (r) => time(r.dischargedAt)],
            ['Trạng thái', (r) => <StayTag row={r} />],
          ]}
          actions={(r) => (
            <>
              <button className="link" onClick={() => go((admin ? 'history/' : 'chart/') + r.id)}>
                {admin ? 'Nhật ký' : 'Hồ sơ'}
              </button>
              {admin && !r.dischargedAt && (
                <Edit
                  edit={() => form(r)}
                  remove={() =>
                    confirm(
                      'Hủy đợt nhập viện',
                      'admissions/' + r.id,
                      'Hủy đợt #' + r.id + ' của ' + r.fullName + ' và trả giường?'
                    )
                  }
                  label="Hủy nhập viện"
                />
              )}
            </>
          )}
        >
          <Filter
            all="Mọi trạng thái"
            value={state}
            onChange={filter}
            items={[
              ['open', 'Đang điều trị'],
              ['closed', 'Đã ra viện'],
            ]}
          />
        </Table>
      </Load>
    </>
  )
}
