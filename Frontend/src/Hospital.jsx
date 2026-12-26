// Minh họa khuôn viên bệnh viện, vẽ bằng SVG để co giãn theo khung đăng nhập.
const range = (n) => Array.from({ length: n }, (_, i) => i)
function Wing({ x, y, w, n, rows, dark }) {
  const h = 610 - y,
    step = w / n
  return (
    <g transform={'translate(' + x + ' ' + y + ')'}>
      <rect width={w} height={h} fill={dark ? '#9dd0dd' : 'url(#wall)'} />
      <path d={'M' + w + ' 0l54 21v' + h + 'H' + w} fill="#6ca9c3" />
      <path d={'M-6 0h' + (w + 12) + 'v10h-' + (w + 12) + 'Z'} fill="white" />
      {range(rows).map((i) => (
        <g key={i} transform={'translate(0 ' + (22 + i * 48) + ')'}>
          <rect width={w} y="0" height="29" fill="#559bbb" />
          {range(n).map((k) => (
            <g key={k}>
              <rect x={k * step + 4} width={step - 5} height="29" fill="url(#glass)" />
              <path d={'M' + (k * step + 1) + ' -1v32'} stroke="#daf2f4" strokeWidth="4" />
            </g>
          ))}
          <rect width={w} y="30" height="4" fill="#f6ffff" />
          <path d={'M' + w + ' 0l54 21v29l-54 -21z'} fill="#397594" />
        </g>
      ))}
    </g>
  )
}
function Tree({ x, y, s = 1, fill = '#289487' }) {
  return (
    <g transform={'translate(' + x + ' ' + y + ') scale(' + s + ')'}>
      <ellipse rx="32" ry="6" fill="#266e7e" opacity=".2" />
      <path d="M0 -26C-72 -20 -26 -132 0 -134C26 -135 69 -25 0 -26" fill={fill} />
      <path d="M0 -26 Q-15 -61 0 -134 C26 -135 69 -25 0 -26" fill="#004878" opacity=".19" />
      <path d="M0 0V-101M0 -40l-17 -22M0 -55l18 -25" stroke="#22586a" fill="none" strokeWidth="4" />
    </g>
  )
}
export default function Hospital() {
  return (
    <svg viewBox="0 0 760 700" preserveAspectRatio="none" className="campus" aria-hidden="true">
      <defs>
        <linearGradient id="glass" x2=".8" y2="1">
          <stop stopColor="#21668e" />
          <stop offset="1" stopColor="#77c7dc" />
        </linearGradient>
        <linearGradient id="wall" x2="0" y2="1">
          <stop stopColor="#fff" />
          <stop offset="1" stopColor="#c2e3ea" />
        </linearGradient>
        <linearGradient id="bush" x2=".9" y2=".1">
          <stop stopColor="#074963" />
          <stop offset="1" stopColor="#0d807e" />
        </linearGradient>
      </defs>
      <circle cx="403" cy="392" r="292" fill="#fff" opacity=".34" />
      <circle cx="598" cy="177" r="51" fill="#fff6ce" />
      <g fill="white" opacity=".82">
        <path d="M0 273q15-32 54-26c15-78 109-80 119-14q49-8 62 40z" />
        <path d="M537 280q9-27 37-25c9-54 84-61 96-1q37-18 58 26z" />
        <path d="M210 150q16-23 39-16c9-41 69-42 76 1q21-9 35 15z" />
      </g>
      <g fill="none" stroke="#44829b" strokeWidth="3" strokeLinecap="round">
        <path d="M153 157q12 0 19 9q4-12 17-14M202 182q7-2 13 7q5-11 13-10M466 124q11-1 21 9q5-12 15-13" />
      </g>
      {range(17).map((i) => (
        <rect
          key={i}
          x={i * 48}
          y={402 - ((i * 37) % 119)}
          width="44"
          height="240"
          fill="#83bfd1"
          opacity=".43"
        />
      ))}
      <path d="M0 462Q104 405 178 481T454 472T760 429V620H0Z" fill="#5fb8b2" />
      <Wing x={82} y={374} w={189} n={7} rows={4} />
      <Wing x={460} y={339} w={177} n={6} rows={5} />
      <Wing x={227} y={238} w={250} n={9} rows={7} />
      <rect x="285" y="207" width="134" height="377" fill="#ecfbfd" />
      <rect x="300" y="220" width="104" height="360" fill="url(#glass)" />
      {range(7).map((i) => (
        <path key={i} d={'M300 ' + (307 + 34 * i) + 'h104'} stroke="#caecf0" strokeWidth="2" />
      ))}
      <path d="M335 308v222M369 308v222" stroke="#caecf0" strokeWidth="3" />
      <path d="M301 433L404 301V377L301 497Z" fill="#fff" opacity=".13" />
      <circle cx="352" cy="264" r="34" fill="white" />
      <path d="M352 241v46M329 264h46" stroke="#02a394" strokeWidth="14" />
      <path d="M0 568H760V700H0Z" fill="#95d6be" />
      <path d="M262 565h185l158 135H18Z" fill="#e1f2ed" />
      <rect x="231" y="515" width="240" height="52" fill="#155775" />
      <path d="M250 520v48m203-48v48m-126-48v48m50-48v48" stroke="#c4e8ee" strokeWidth="12" />
      <path d="M192 508l45-26h228l47 26" fill="#6cb1c7" />
      <rect x="192" y="506" width="320" height="29" rx="2" fill="#fff" />
      <text
        x="352"
        y="526"
        fontSize="15"
        fontWeight="700"
        fill="#04607a"
        textAnchor="middle"
        letterSpacing="2.2"
      >
        BỆNH VIỆN AN KHANG
      </text>
      <path d="M196 535h310" stroke="#008b87" strokeWidth="6" />
      <path d="M0 610H760V700H0Z" fill="#78a9be" />
      <path d="M0 647H760" stroke="#ebfffe" strokeWidth="5" strokeDasharray="53 34" />
      <Tree x={183} y={582} s={0.8} fill="#60bb8e" />
      <Tree x={95} y={594} s={1.24} />
      <Tree x={45} y={597} s={0.84} fill="#48ba95" />
      <Tree x={669} y={577} s={1.49} />
      <Tree x={607} y={588} s={0.92} fill="#48b994" />
      <Tree x={716} y={589} s={0.81} fill="#65c697" />
      <g transform="translate(410 549)">
        <ellipse cx="83" cy="76" rx="100" ry="8" fill="#235b77" opacity=".4" />
        <rect x="20" y="-8" width="24" height="10" rx="4" fill="#ff7864" />
        <path d="M0 67V12Q0 0 10 0H118Q127 0 129 9l6 25 26 8q11 3 11 12v13Z" fill="white" />
        <path d="M96 9h23l7 25H96ZM10 9h25v25H10Z" fill="#256787" />
        <path d="M0 46h171v9H0Z" fill="#ef7667" />
        <path d="M63 8v28M49 22h28" stroke="#f26e65" strokeWidth="9" />
        {[34, 137].map((x) => (
          <g key={x}>
            <circle cx={x} cy="65" r="15" fill="#17435b" />
            <circle cx={x} cy="65" r="7" fill="#c6ebed" />
          </g>
        ))}
      </g>
      <path
        fill="url(#bush)"
        d="M0 700V511q52 0 74 72q64-14 70 57q60-10 83 60M760 700V505q-75 22-68 94q-69-24-77 49q-46-7-66 52"
      />
      <path
        d="M0 588q50-7 83 66q63-4 80 46H0M760 576q-53 32-65 83q-52-10-72 41h137"
        fill="#0c535e"
      />
    </svg>
  )
}
