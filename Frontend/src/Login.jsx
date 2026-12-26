import React, { useState } from 'react'
import { UserRound, KeyRound, Eye, EyeOff, ArrowRight, ShieldCheck, Activity } from 'lucide-react'
import { call, reset } from './api'
import { Brand, ErrorBox } from './ui'
import Hospital from './Hospital'
export default function Login({ onUser, message }) {
  const [show, toggle] = useState(false),
    [busy, wait] = useState(false),
    [error, fail] = useState(message)
  async function submit(e) {
    e.preventDefault()
    wait(true)
    fail('')
    const { username, password } = Object.fromEntries(new FormData(e.target))
    try {
      const result = await call('auth/login', 'POST', { username: username.trim(), password })
      if (!result.accessToken) throw Error('Đăng nhập không thành công.')
      sessionStorage.setItem('session', result.accessToken)
      sessionStorage.setItem('expires', Date.now() + 1000 * result.expiresIn)
      onUser(await call('auth/me'))
    } catch (err) {
      reset()
      fail(err.message)
      wait(false)
    }
  }
  return (
    <main className="login">
      <section className="auth">
        <Brand />
        <form onSubmit={submit}>
          <div className="eyebrow">
            <span /> Cổng thông tin bệnh viện
          </div>
          <h1>Đăng nhập</h1>
          <p>Sử dụng tài khoản do bệnh viện cung cấp.</p>
          <label>
            Tên đăng nhập
            <div className="inputIcon">
              <UserRound />
              <input
                name="username"
                autoComplete="username"
                required
                placeholder="Nhập tên đăng nhập"
              />
            </div>
          </label>
          <label>
            Mật khẩu
            <div className="inputIcon">
              <KeyRound />
              <input
                name="password"
                type={show ? 'text' : 'password'}
                autoComplete="current-password"
                required
                placeholder="Nhập mật khẩu"
              />
              <button
                className="icon"
                type="button"
                aria-label={show ? 'Ẩn mật khẩu' : 'Hiện mật khẩu'}
                onClick={() => toggle(!show)}
              >
                {show ? <EyeOff /> : <Eye />}
              </button>
            </div>
          </label>
          <ErrorBox text={error} />
          <button className="primary" disabled={busy}>
            {busy ? 'Đang đăng nhập…' : 'Đăng nhập'} <ArrowRight />
          </button>
        </form>
        <small>
          <ShieldCheck /> Vui lòng đăng xuất sau khi sử dụng.
        </small>
      </section>
      <aside className="visual">
        <div>
          <Activity />
          <h2>
            Đồng hành cùng bạn
            <br />
            trên hành trình sức khỏe.
          </h2>
        </div>
        <Hospital />
      </aside>
    </main>
  )
}
