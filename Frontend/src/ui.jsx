import React, { useState, useEffect, useRef, createContext, useContext } from 'react'
import {
  ChevronLeft,
  ChevronRight,
  Search,
  Inbox,
  LoaderCircle,
  X,
  AlertCircle,
  Check,
  Plus,
  Pencil,
  Trash2,
  Printer,
} from 'lucide-react'
import { call, matches } from './api'
export const Context = createContext(null)
export const useApp = () => useContext(Context)
export function Brand() {
  return (
    <div className="brand">
      <img width="45" src="./logo.svg" alt="" />
      <div>
        <b>An Khang</b>
        <small>BỆNH VIỆN ĐA KHOA</small>
      </div>
    </div>
  )
}
export function Tag({ children, tone = 'green' }) {
  return <span className={'tag ' + tone}>{children}</span>
}
export function ErrorBox({ text }) {
  return text ? (
    <div className="error" role="alert">
      <AlertCircle size={18} />
      {text}
    </div>
  ) : null
}
export function Load({ state, children }) {
  const { refresh } = useApp()
  if (state?.error)
    return (
      <div className="card pad">
        <ErrorBox text={state.error} />
        <button onClick={refresh}>Thử lại</button>
      </div>
    )
  if (state?.busy)
    return (
      <div className="empty">
        <LoaderCircle className="spin" />
        Đang tải dữ liệu…
      </div>
    )
  return children
}
export function Empty({ text = 'Chưa có dữ liệu' }) {
  return (
    <div className="empty">
      <Inbox />
      {text}
    </div>
  )
}
export function Title({ title, sub, children }) {
  return (
    <div className="head">
      <div>
        <h1>{title}</h1>
        {sub && <p>{sub}</p>}
      </div>
      <div className="actions">{children}</div>
    </div>
  )
}
export function Add({ onClick, children }) {
  return (
    <button className="primary" onClick={onClick}>
      <Plus />
      {children}
    </button>
  )
}
export function Edit({ edit, remove, label = 'Xóa' }) {
  return (
    <>
      {edit && (
        <button className="icon" aria-label="Sửa" title="Sửa" onClick={edit}>
          <Pencil />
        </button>
      )}
      {remove && (
        <button className="icon danger" title={label} aria-label={label} onClick={remove}>
          <Trash2 />
        </button>
      )}
    </>
  )
}
export function Print() {
  return (
    <button onClick={() => window.print()}>
      <Printer />
      In
    </button>
  )
}
export function Tabs({ items, value, onChange }) {
  return (
    <div className="tabs">
      {items.map(([k, s]) => (
        <button key={k} className={value === k ? 'active' : ''} onClick={() => onChange(k)}>
          {s}
        </button>
      ))}
    </div>
  )
}
export function Filter({ value, onChange, items, all }) {
  return (
    <select aria-label={all} value={value} onChange={(e) => onChange(e.target.value)}>
      <option value="">{all}</option>
      {items.map(([k, v]) => (
        <option key={k} value={k}>
          {v}
        </option>
      ))}
    </select>
  )
}
export function SearchBox({ q, setQ, hint }) {
  return (
    <label className="search">
      <Search />
      <input
        type="search"
        placeholder={hint || 'Tìm kiếm…'}
        value={q}
        onChange={(e) => setQ(e.target.value)}
      />
    </label>
  )
}
export function Table({
  rows,
  cols,
  actions,
  children,
  hint,
  empty,
  size = 10,
  search = true,
  heading,
  match = matches,
}) {
  const [q, setQ] = useState(''),
    [index, setIndex] = useState(0)
  const filtered = q ? rows.filter((x) => match(x, q)) : rows
  const pages = Math.max(1, Math.ceil(filtered.length / size)),
    page = Math.min(index, pages - 1)
  return (
    <section className="card tableCard">
      {(search || children || heading) && (
        <div className="tools">
          {heading && <h2>{heading}</h2>}
          {search && (
            <SearchBox
              q={q}
              setQ={(v) => {
                setQ(v)
                setIndex(0)
              }}
              hint={hint}
            />
          )}
          {children}
        </div>
      )}
      {filtered.length ? (
        <>
          <div className="scroll">
            <table>
              <thead>
                <tr>
                  {cols.map(([label]) => (
                    <th key={label}>{label}</th>
                  ))}
                  {actions && <th>Thao tác</th>}
                </tr>
              </thead>
              <tbody>
                {filtered.slice(page * size, page * size + size).map((r, i) => (
                  <tr key={r.id ?? i}>
                    {cols.map(([label, get]) => (
                      <td key={label}>{(typeof get === 'string' ? r[get] : get(r)) ?? '—'}</td>
                    ))}
                    {actions && (
                      <td>
                        <div className="actions">{actions(r)}</div>
                      </td>
                    )}
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
          {(search || pages > 1) && (
            <div className="foot">
              <span>{filtered.length} kết quả</span>
              <div className="actions">
                <button
                  aria-label="Trang trước"
                  disabled={!page}
                  onClick={() => setIndex(page - 1)}
                >
                  <ChevronLeft />
                </button>
                Trang {page + 1} / {pages}
                <button
                  aria-label="Trang sau"
                  disabled={page + 1 >= pages}
                  onClick={() => setIndex(page + 1)}
                >
                  <ChevronRight />
                </button>
              </div>
            </div>
          )}
        </>
      ) : (
        <Empty text={q ? 'Không có kết quả phù hợp' : empty} />
      )}
    </section>
  )
}
export function Details({ items }) {
  return (
    <dl>
      {items.map(([k, v]) => (
        <div key={k}>
          <dt>{k}</dt>
          <dd>{v ?? '—'}</dd>
        </div>
      ))}
    </dl>
  )
}
export function Dialog({ config, close, done }) {
  const {
    title,
    fields = [],
    initial = {},
    path,
    method = 'POST',
    body,
    content,
    submit = 'Lưu',
    danger,
    after,
  } = config
  const [v, set] = useState(initial),
    [busy, wait] = useState(false),
    [error, fail] = useState('')
  const ref = useRef()
  useEffect(() => {
    const d = ref.current
    d.showModal()
    return () => d.close()
  }, [])
  const visible = fields.filter((f) => !f.when || f.when(v))
  async function save(e) {
    e.preventDefault()
    if (busy || !path) return
    fail('')
    wait(true)
    try {
      const values = {}
      for (const f of visible) {
        const x = v[f.name]
        if (f.type === 'checkbox') values[f.name] = !!x
        else if (x == null || String(x).trim() === '') {
          if (!f.optional) throw Error('Vui lòng nhập ' + f.label.toLowerCase() + '.')
          values[f.name] = null
        } else
          values[f.name] =
            f.type === 'number' || f.numeric
              ? Number(x)
              : f.type === 'datetime-local'
                ? new Date(x).toISOString()
                : f.type === 'password'
                  ? x
                  : String(x).trim()
      }
      const payload = body ? body(values) : fields.length ? values : undefined
      const result = await call(typeof path === 'function' ? path(values) : path, method, payload)
      done(result, after)
    } catch (err) {
      fail(err.message)
      wait(false)
    }
  }
  return (
    <dialog
      ref={ref}
      onCancel={(e) => {
        e.preventDefault()
        if (!busy) close()
      }}
    >
      <form onSubmit={save}>
        <div className="dialogHead">
          <h2>{title}</h2>
          <button type="button" className="icon" aria-label="Đóng" onClick={close} disabled={busy}>
            <X />
          </button>
        </div>
        <div className="dialogBody">
          {content}
          <div className="fields">
            {visible.map((f) => {
              const value = v[f.name] ?? '',
                opts = typeof f.options === 'function' ? f.options(v) : f.options
              const props = {
                name: f.name,
                required: !f.optional && f.type !== 'checkbox',
                value,
                onChange: (e) => {
                  const val = f.type === 'checkbox' ? e.target.checked : e.target.value
                  set({ ...v, [f.name]: val, ...f.reset })
                },
                placeholder: f.placeholder,
              }
              return (
                <label
                  key={f.name}
                  className={
                    (f.full || f.type === 'textarea' || visible.length === 1 ? 'wide ' : '') +
                    (f.type === 'checkbox' ? 'check' : '')
                  }
                >
                  {f.type !== 'checkbox' && (
                    <span>
                      {f.label}
                      {!f.optional && <i> *</i>}
                    </span>
                  )}
                  {f.type === 'select' ? (
                    <select {...props}>
                      <option value="">
                        {opts.length
                          ? 'Chọn ' + f.label.toLowerCase()
                          : 'Không có lựa chọn phù hợp'}
                      </option>
                      {opts.map(([id, text]) => (
                        <option key={id} value={id}>
                          {text}
                        </option>
                      ))}
                    </select>
                  ) : f.type === 'textarea' ? (
                    <textarea {...props} rows="3" maxLength={f.maxLength || 2000} />
                  ) : (
                    <input
                      {...props}
                      checked={f.type === 'checkbox' ? !!value : undefined}
                      type={f.type}
                      step={f.type === 'number' ? 1 : undefined}
                      min={f.min ?? (f.type === 'number' ? 0 : undefined)}
                      max={f.max}
                      pattern={f.pattern}
                      minLength={f.minLength}
                      maxLength={f.maxLength}
                      autoComplete={f.type === 'password' ? 'new-password' : 'off'}
                    />
                  )}
                  {f.type === 'checkbox' && f.label}
                  {f.help && <small>{f.help}</small>}
                </label>
              )
            })}
          </div>
        </div>
        <ErrorBox text={error} />
        <div className="dialogFoot">
          <button type="button" onClick={close} disabled={busy}>
            {path ? 'Quay lại' : 'Đóng'}
          </button>
          {path && (
            <button disabled={busy} className={danger ? 'redButton' : 'primary'}>
              {busy ? <LoaderCircle className="spin" /> : <Check />}
              {submit}
            </button>
          )}
        </div>
      </form>
    </dialog>
  )
}
