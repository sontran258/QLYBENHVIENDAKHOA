import React, { useState, useEffect } from 'react'
import { createRoot } from 'react-dom/client'
import {
  LayoutDashboard,
  Users,
  ClipboardPlus,
  Hospital,
  DoorOpen,
  BedDouble,
  ContactRound,
  BookHeart,
  CalendarDays,
  ReceiptText,
  ChartColumn,
  LogOut,
  Menu,
  RefreshCw,
  ChevronRight,
  CheckCircle2,
  PanelLeft,
  History,
} from 'lucide-react'
import { Context, Brand, Dialog, Load } from './ui'
import { call, reset, roles, useData } from './api'
import Login from './Login'
import Home from './Home'
import { Facilities, Beds, Staff, Patients, Admissions } from './Management'
import { Records, Chart, Schedule, HistoryPage } from './Clinical'
import { Invoices, Reports } from './Finance'
import './style.css'

function App() {
  const [user, onUser] = useState(null),
    [pending, setPending] = useState(!!sessionStorage.getItem('session')),
    [message, setMessage] = useState('')
  function logout(expired = false) {
    reset()
    location.hash = ''
    onUser(null)
    setMessage(expired ? 'Phiên đã hết hạn. Vui lòng đăng nhập lại.' : '')
  }
  useEffect(() => {
    if (pending)
      call('auth/me')
        .then(onUser)
        .catch(() => logout(true))
        .finally(() => setPending(false))
  }, [])
  useEffect(() => {
    if (!user) return
    const expire = () => logout(true)
    window.addEventListener('expired', expire)
    const t = setTimeout(expire, Math.max(0, +sessionStorage.getItem('expires') - Date.now()))
    return () => {
      clearTimeout(t)
      window.removeEventListener('expired', expire)
    }
  }, [user])
  if (pending) return <div className="empty">Đang kiểm tra phiên đăng nhập…</div>
  return user ? (
    <Workspace user={user} logout={() => logout()} />
  ) : (
    <Login message={message} onUser={onUser} />
  )
}
function Workspace({ user, logout }) {
  const role = user.role,
    admin = role === 'Admin',
    doctor = role === 'Doctor',
    patient = role === 'Patient',
    finance = role === 'Accountant'
  const reception = !finance && !patient,
    clinical = !finance && !admin
  const [version, reload] = useState(0),
    [modal, open] = useState(null),
    [toast, notify] = useState(''),
    [mobile, toggle] = useState(false),
    [hash, route] = useState(location.hash)
  const refresh = () => reload((n) => n + 1)
  useEffect(() => {
    const change = () => {
      route(location.hash)
      refresh()
      toggle(false)
      open(null)
      window.scrollTo(0, 0)
    }
    window.addEventListener('hashchange', change)
    return () => window.removeEventListener('hashchange', change)
  }, [])
  useEffect(() => {
    if (toast) {
      const id = setTimeout(() => notify(''), 4500)
      return () => clearTimeout(id)
    }
  }, [toast])
  const menu = [
    ['home', 'Tổng quan', LayoutDashboard, Home, true, 'Không gian làm việc'],
    ['patients', patient ? 'Thông tin của tôi' : 'Bệnh nhân', Users, Patients, !finance],
    [
      'admissions',
      patient ? 'Lịch sử nhập viện' : 'Nhập viện',
      ClipboardPlus,
      Admissions,
      !finance,
    ],
    ['records', 'Bệnh án điện tử', BookHeart, Records, clinical],
    ['schedule', 'Phẫu thuật, thủ thuật', CalendarDays, Schedule, clinical],
    ['departments', 'Khoa chuyên môn', Hospital, Facilities, reception, 'Bệnh viện'],
    ['wards', 'Phòng bệnh', DoorOpen, Facilities, reception],
    ['beds', 'Giường bệnh', BedDouble, Beds, reception],
    ['staff', 'Nhân viên', ContactRound, Staff, reception],
    ['invoices', 'Hóa đơn viện phí', ReceiptText, Invoices, finance || patient, 'Tài chính'],
    ['reports', 'Báo cáo', ChartColumn, Reports, !patient, 'Thống kê'],
    ['history', 'Nhật ký thay đổi', History, HistoryPage, admin || doctor],
  ].filter((x) => x[4])
  const [key, id, tab] = hash.replace(/^#\/?/, '').split('/')
  const detail = key === 'chart' && clinical && /^\d+$/.test(id)
  const [page, title, , View] = detail
    ? ['chart', 'Hồ sơ điều trị', null, Chart]
    : menu.find((x) => x[0] === key) || menu[0]
  const data = {},
    states = []
  // Each request is limited by the current role on both client and server.
  function collect(name, state) {
    states.push(state)
    data[name] = state.data || []
  }
  const needs = (...views) => views.includes(page)
  collect(
    'departments',
    useData(
      reception && needs('home', 'admissions', 'departments', 'wards', 'beds', 'staff')
        ? 'departments'
        : null,
      version
    )
  )
  collect(
    'wards',
    useData(
      reception && needs('home', 'admissions', 'departments', 'wards', 'beds') ? 'wards' : null,
      version
    )
  )
  collect(
    'beds',
    useData(
      reception && needs('home', 'admissions', 'departments', 'wards', 'beds') ? 'beds' : null,
      version
    )
  )
  collect('doctors', useData(reception && needs('admissions', 'staff') ? 'doctors' : null, version))
  collect(
    'patients',
    useData(!finance && needs('home', 'patients', 'admissions') ? 'patients' : null, version)
  )
  collect(
    'admissions',
    useData(
      !finance && needs('home', 'patients', 'admissions', 'history', 'schedule', 'chart')
        ? 'admissions'
        : null,
      version
    )
  )
  collect(
    'invoices',
    useData((finance || patient) && needs('home', 'invoices') ? 'invoices' : null, version)
  )
  collect('freeBeds', useData(admin && page === 'admissions' ? 'beds/available' : null, version))
  const state = states.find((x) => x.error) || states.find((x) => x.busy)
  const confirm = (title, path, content, method = 'DELETE', body, after) =>
    open({
      title,
      submit: 'Xác nhận',
      content: <p>{content}</p>,
      danger: method === 'DELETE',
      path,
      method,
      body: () => body,
      after,
    })
  const ctx = {
    ...data,
    user,
    role,
    admin,
    doctor,
    patient,
    finance,
    reception,
    clinical,
    version,
    refresh,
    open,
    confirm,
    page,
    id: Number(id),
    tab,
  }
  return (
    <Context.Provider value={ctx}>
      <div className="layout">
        {mobile && <div className="shade" onClick={() => toggle(false)} />}
        <aside className={'sidebar ' + (mobile ? 'shown' : '')}>
          <Brand />
          <nav>
            {menu.map(([k, t, Icon, , _, group]) => (
              <React.Fragment key={k}>
                {group && <small>{group}</small>}
                <a
                  href={'#/' + k}
                  onClick={() => toggle(false)}
                  className={(detail ? 'records' : page) === k ? 'selected' : ''}
                >
                  <Icon />
                  {t}
                </a>
              </React.Fragment>
            ))}
          </nav>
          <button className="logout" onClick={logout}>
            <LogOut />
            Đăng xuất
          </button>
        </aside>
        <div className="work">
          <header>
            <button aria-label="Mở trình đơn" className="mobile icon" onClick={() => toggle(true)}>
              <Menu />
            </button>
            <div className="crumb">
              <PanelLeft />
              An Khang
              <ChevronRight />
            </div>
            <strong>{title}</strong>
            <div className="right">
              <button className="icon" aria-label="Làm mới" title="Làm mới" onClick={refresh}>
                <RefreshCw className={state?.busy ? 'spin' : ''} />
              </button>
              <button
                className="profile"
                onClick={() =>
                  open({
                    title: 'Tài khoản hiện tại',
                    content: (
                      <>
                        <p>
                          {user.username} · {roles[role]}
                        </p>
                        <button type="button" onClick={logout}>
                          <LogOut />
                          Đăng xuất
                        </button>
                      </>
                    ),
                  })
                }
              >
                <span className="avatar">{user.username.slice(0, 2).toUpperCase()}</span>
                <span>
                  <b>{user.username}</b>
                  <small>{roles[role]}</small>
                </span>
              </button>
            </div>
          </header>
          <main className="content">
            <Load state={state}>
              <View key={hash} />
            </Load>
          </main>
        </div>
        {modal && (
          <Dialog
            config={modal}
            close={() => open(null)}
            done={(res, after) => {
              open(null)
              refresh()
              notify(
                res?.invoiceId
                  ? 'Ra viện thành công. Hóa đơn #' + res.invoiceId
                  : 'Đã lưu thay đổi' + (res?.id ? ' · Mã #' + res.id : '')
              )
              after?.(res)
            }}
          />
        )}
        {toast && (
          <div role="status" className="toast">
            <CheckCircle2 />
            {toast}
          </div>
        )}
      </div>
    </Context.Provider>
  )
}
createRoot(document.getElementById('root')).render(<App />)
