import React, { useState, useEffect, useCallback } from 'react';
import './App.css';

const API = 'http://localhost:5008';

// ─── Helpers ────────────────────────────────────────────────────
const getImgUrl = (url) => {
  if (!url) return 'https://placehold.co/400x530/f3f4f6/9ca3af?text=No+Image';
  if (url.startsWith('http://') || url.startsWith('https://')) return url;
  return `${API}${url.startsWith('/') ? url : '/' + url}`;
};
const fmtPrice = (p) => new Intl.NumberFormat('vi-VN').format(p) + ' đ';
const fmtDate = (str) => {
  if (!str) return '';
  const d = new Date(str);
  return isNaN(d) ? str : d.toLocaleDateString('vi-VN');
};

// ─── Storage helpers ─────────────────────────────────────────────
const saveUser  = (u) => localStorage.setItem('cms_user', JSON.stringify(u));
const loadUser  = ()  => { try { return JSON.parse(localStorage.getItem('cms_user')); } catch { return null; } };
const clearUser = ()  => localStorage.removeItem('cms_user');

// ─── SVG Icons ───────────────────────────────────────────────────
const PhoneIcon  = () => <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2"><path d="M22 16.92v3a2 2 0 01-2.18 2 19.79 19.79 0 01-8.63-3.07A19.5 19.5 0 013.07 10.8 19.79 19.79 0 01.08 2.18 2 2 0 012.07 0h3a2 2 0 012 1.72c.127.96.361 1.903.7 2.81a2 2 0 01-.45 2.11L6.09 7.91a16 16 0 006 6l1.27-1.27a2 2 0 012.11-.45c.907.339 1.85.573 2.81.7A2 2 0 0122 14.92z"/></svg>;
const MailIcon   = () => <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2"><path d="M4 4h16c1.1 0 2 .9 2 2v12c0 1.1-.9 2-2 2H4c-1.1 0-2-.9-2-2V6c0-1.1.9-2 2-2z"/><polyline points="22,6 12,13 2,6"/></svg>;
const SearchIcon = () => <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2" width="16" height="16"><circle cx="11" cy="11" r="8"/><line x1="21" y1="21" x2="16.65" y2="16.65"/></svg>;
const CartIcon   = () => <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2" width="22" height="22"><circle cx="9" cy="21" r="1"/><circle cx="20" cy="21" r="1"/><path d="M1 1h4l2.68 13.39a2 2 0 002 1.61h9.72a2 2 0 001.96-1.61l1.64-8.39H6"/></svg>;
const UserIcon   = () => <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2" width="16" height="16"><path d="M20 21v-2a4 4 0 00-4-4H8a4 4 0 00-4 4v2"/><circle cx="12" cy="7" r="4"/></svg>;
const GridIcon   = () => <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2" width="14" height="14"><rect x="3" y="3" width="7" height="7"/><rect x="14" y="3" width="7" height="7"/><rect x="14" y="14" width="7" height="7"/><rect x="3" y="14" width="7" height="7"/></svg>;
const EyeIcon    = () => <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2" width="18" height="18"><path d="M1 12s4-8 11-8 11 8 11 8-4 8-11 8-11-8-11-8z"/><circle cx="12" cy="12" r="3"/></svg>;
const EyeOffIcon = () => <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2" width="18" height="18"><path d="M17.94 17.94A10.07 10.07 0 0112 20c-7 0-11-8-11-8a18.45 18.45 0 015.06-5.94M9.9 4.24A9.12 9.12 0 0112 4c7 0 11 8 11 8a18.5 18.5 0 01-2.16 3.19m-6.72-1.07a3 3 0 11-4.24-4.24"/><line x1="1" y1="1" x2="23" y2="23"/></svg>;
const MapPinIcon = () => <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2" width="14" height="14"><path d="M21 10c0 7-9 13-9 13s-9-6-9-13a9 9 0 0118 0z"/><circle cx="12" cy="10" r="3"/></svg>;
const LogoutIcon = () => <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2" width="15" height="15"><path d="M9 21H5a2 2 0 01-2-2V5a2 2 0 012-2h4"/><polyline points="16 17 21 12 16 7"/><line x1="21" y1="12" x2="9" y2="12"/></svg>;

// ════════════════════════════════════════════════════════════════
// TRANG ĐĂNG NHẬP
// ════════════════════════════════════════════════════════════════
function LoginPage({ onLogin, goRegister, goForgot, goHome, showToast }) {
  const [form, setForm]       = useState({ username: '', password: '' });
  const [showPw, setShowPw]   = useState(false);
  const [loading, setLoading] = useState(false);
  const [error, setError]     = useState('');

  const handleSubmit = async (e) => {
    e.preventDefault();
    setError('');
    if (!form.username || !form.password) { setError('Vui lòng nhập đầy đủ thông tin.'); return; }
    setLoading(true);
    try {
      const res  = await fetch(`${API}/api/auth/login`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ username: form.username, password: form.password })
      });
      const data = await res.json();
      if (!res.ok) { setError(data.message || 'Đăng nhập thất bại.'); return; }
      saveUser(data.user);
      onLogin(data.user);
      showToast(`Chào mừng trở lại, ${data.user.fullName || data.user.username}! 🎉`);
      goHome();
    } catch {
      setError('Không thể kết nối đến máy chủ. Vui lòng kiểm tra lại.');
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="auth-page">
      <div className="auth-card">
        <div className="auth-brand" onClick={goHome}>
          DiepCMS<span>.Fashion</span>
        </div>
        <h2 className="auth-title">Đăng nhập tài khoản</h2>
        <p className="auth-subtitle">Chào mừng bạn quay trở lại!</p>

        {error && <div className="auth-error">{error}</div>}

        <form onSubmit={handleSubmit} className="auth-form">
          <div className="field-group">
            <label>Tên đăng nhập</label>
            <input
              type="text"
              placeholder="Nhập tên đăng nhập..."
              value={form.username}
              onChange={e => setForm(f => ({ ...f, username: e.target.value }))}
              autoFocus
              autoComplete="username"
            />
          </div>
          <div className="field-group">
            <label>Mật khẩu</label>
            <div className="pw-wrap">
              <input
                type={showPw ? 'text' : 'password'}
                placeholder="Nhập mật khẩu..."
                value={form.password}
                onChange={e => setForm(f => ({ ...f, password: e.target.value }))}
                autoComplete="current-password"
              />
              <button type="button" className="pw-toggle" onClick={() => setShowPw(v => !v)}>
                {showPw ? <EyeOffIcon /> : <EyeIcon />}
              </button>
            </div>
          </div>

          <div style={{ textAlign: 'right', marginTop: '8px', marginBottom: '16px' }}>
            <button type="button" className="auth-link-btn" onClick={goForgot} style={{ fontSize: '13px', color: 'var(--primary)' }}>Quên mật khẩu?</button>
          </div>

          <button type="submit" className="auth-submit-btn" disabled={loading}>
            {loading ? <span className="btn-spinner" /> : null}
            {loading ? 'Đang đăng nhập...' : 'Đăng nhập'}
          </button>
        </form>

        <div className="auth-divider"><span>hoặc</span></div>

        <p className="auth-switch">
          Chưa có tài khoản?{' '}
          <button type="button" className="auth-link-btn" onClick={goRegister}>
            Đăng ký ngay
          </button>
        </p>
        <p className="auth-back">
          <button type="button" className="auth-link-btn" onClick={goHome}>
            ← Quay lại trang chủ
          </button>
        </p>
      </div>
    </div>
  );
}

// ════════════════════════════════════════════════════════════════
// TRANG QUÊN MẬT KHẨU
// ════════════════════════════════════════════════════════════════
function ForgotPasswordPage({ goLogin, goHome, showToast }) {
  const [email, setEmail] = useState('');
  const [loading, setLoading] = useState(false);
  const [success, setSuccess] = useState(false);

  const handleSubmit = async (e) => {
    e.preventDefault();
    if (!email) { showToast('Vui lòng nhập Email!'); return; }
    setLoading(true);
    try {
      const res = await fetch(`${API}/api/auth/forgot-password`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ email })
      });
      const data = await res.json();
      if (!res.ok) throw new Error(data.message || 'Lỗi hệ thống');
      setSuccess(true);
      showToast('Đã gửi mật khẩu tạm thời vào email!');
    } catch (err) {
      showToast(err.message);
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="auth-page">
      <div className="auth-card">
        <div className="auth-brand" onClick={goHome}>
          DiepCMS<span>.Fashion</span>
        </div>
        <h2 className="auth-title">Quên Mật Khẩu</h2>
        <p className="auth-subtitle">Nhập email của bạn để nhận mật khẩu khôi phục</p>

        {success ? (
          <div style={{ textAlign: 'center' }}>
            <div className="auth-success" style={{ marginBottom: '20px', padding: '15px', background: '#dcfce3', color: '#166534', borderRadius: '8px' }}>
              Mật khẩu tạm thời đã được gửi đến email <strong>{email}</strong> thành công!
            </div>
            <button type="button" className="auth-submit-btn" onClick={goLogin}>
              Quay lại Đăng nhập
            </button>
          </div>
        ) : (
          <form onSubmit={handleSubmit} className="auth-form">
            <div className="field-group">
              <label>Email đăng ký</label>
              <input
                type="email"
                placeholder="Nhập email tài khoản..."
                value={email}
                onChange={e => setEmail(e.target.value)}
                autoFocus
              />
            </div>
            <button type="submit" className="auth-submit-btn" disabled={loading}>
              {loading ? <span className="btn-spinner" /> : null}
              {loading ? 'Đang gửi...' : 'Gửi yêu cầu'}
            </button>
          </form>
        )}

        <div className="auth-divider"><span>hoặc</span></div>
        <p className="auth-switch">
          Nhớ ra mật khẩu?{' '}
          <button type="button" className="auth-link-btn" onClick={goLogin}>Đăng nhập</button>
        </p>
      </div>
    </div>
  );
}

// ════════════════════════════════════════════════════════════════
// TRANG ĐĂNG KÝ
// ════════════════════════════════════════════════════════════════
function RegisterPage({ onLogin, goLogin, goHome, showToast }) {
  const [form, setForm]         = useState({ username: '', email: '', fullName: '', password: '', confirm: '' });
  const [showPw, setShowPw]     = useState(false);
  const [showCfm, setShowCfm]   = useState(false);
  const [loading, setLoading]   = useState(false);
  const [error, setError]       = useState('');
  const [success, setSuccess]   = useState('');

  const handleSubmit = async (e) => {
    e.preventDefault();
    setError(''); setSuccess('');
    if (!form.username || !form.email || !form.password || !form.confirm) { setError('Vui lòng nhập đầy đủ các trường bắt buộc.'); return; }
    if (form.password.length < 6) { setError('Mật khẩu phải có ít nhất 6 ký tự.'); return; }
    if (form.password !== form.confirm) { setError('Xác nhận mật khẩu không khớp.'); return; }

    setLoading(true);
    try {
      const res  = await fetch(`${API}/api/auth/register`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ username: form.username, email: form.email, password: form.password, fullName: form.fullName })
      });
      const data = await res.json();
      if (!res.ok) { setError(data.message || 'Đăng ký thất bại.'); return; }

      // Tự động đăng nhập sau khi đăng ký thành công
      saveUser(data.user);
      onLogin(data.user);
      showToast(`Đăng ký thành công! Chào mừng ${data.user.fullName || data.user.username} 🎉`);
      goHome();
    } catch {
      setError('Không thể kết nối đến máy chủ. Vui lòng kiểm tra lại.');
    } finally {
      setLoading(false);
    }
  };

  // Tính độ mạnh mật khẩu
  const pwStrength = (() => {
    const p = form.password;
    if (!p) return null;
    let score = 0;
    if (p.length >= 6)  score++;
    if (p.length >= 10) score++;
    if (/[A-Z]/.test(p)) score++;
    if (/[0-9]/.test(p)) score++;
    if (/[^A-Za-z0-9]/.test(p)) score++;
    if (score <= 1) return { label: 'Yếu', cls: 'pw-weak',   w: '30%'  };
    if (score <= 3) return { label: 'Trung bình', cls: 'pw-medium', w: '60%'  };
    return              { label: 'Mạnh', cls: 'pw-strong', w: '100%' };
  })();

  return (
    <div className="auth-page">
      <div className="auth-card auth-card-wide">
        <div className="auth-brand" onClick={goHome}>
          DiepCMS<span>.Fashion</span>
        </div>
        <h2 className="auth-title">Tạo tài khoản mới</h2>
        <p className="auth-subtitle">Tham gia cùng hàng nghìn khách hàng của chúng tôi</p>

        {error   && <div className="auth-error">{error}</div>}
        {success && <div className="auth-success">{success}</div>}

        <form onSubmit={handleSubmit} className="auth-form">
          <div className="field-row">
            <div className="field-group">
              <label>Tên đăng nhập <span className="req">*</span></label>
              <input
                type="text"
                placeholder="Ví dụ: nguyenvana"
                value={form.username}
                onChange={e => setForm(f => ({ ...f, username: e.target.value }))}
                autoFocus
                autoComplete="username"
              />
            </div>
            <div className="field-group">
              <label>Họ và tên</label>
              <input
                type="text"
                placeholder="Ví dụ: Nguyễn Văn A"
                value={form.fullName}
                onChange={e => setForm(f => ({ ...f, fullName: e.target.value }))}
                autoComplete="name"
              />
            </div>
          </div>

          <div className="field-group">
            <label>Địa chỉ Email <span className="req">*</span></label>
            <input
              type="email"
              placeholder="Ví dụ: hotro@diepcms.net"
              value={form.email}
              onChange={e => setForm(f => ({ ...f, email: e.target.value }))}
              autoComplete="email"
            />
          </div>

          <div className="field-group">
            <label>Mật khẩu <span className="req">*</span></label>
            <div className="pw-wrap">
              <input
                type={showPw ? 'text' : 'password'}
                placeholder="Ít nhất 6 ký tự..."
                value={form.password}
                onChange={e => setForm(f => ({ ...f, password: e.target.value }))}
                autoComplete="new-password"
              />
              <button type="button" className="pw-toggle" onClick={() => setShowPw(v => !v)}>
                {showPw ? <EyeOffIcon /> : <EyeIcon />}
              </button>
            </div>
            {pwStrength && (
              <div className="pw-strength">
                <div className="pw-bar"><div className={`pw-fill ${pwStrength.cls}`} style={{ width: pwStrength.w }} /></div>
                <span className={pwStrength.cls}>{pwStrength.label}</span>
              </div>
            )}
          </div>

          <div className="field-group">
            <label>Xác nhận mật khẩu <span className="req">*</span></label>
            <div className="pw-wrap">
              <input
                type={showCfm ? 'text' : 'password'}
                placeholder="Nhập lại mật khẩu..."
                value={form.confirm}
                onChange={e => setForm(f => ({ ...f, confirm: e.target.value }))}
                autoComplete="new-password"
              />
              <button type="button" className="pw-toggle" onClick={() => setShowCfm(v => !v)}>
                {showCfm ? <EyeOffIcon /> : <EyeIcon />}
              </button>
            </div>
            {form.confirm && form.password !== form.confirm && (
              <span className="field-err">Mật khẩu không khớp</span>
            )}
            {form.confirm && form.password === form.confirm && form.confirm.length > 0 && (
              <span className="field-ok">✓ Mật khẩu khớp</span>
            )}
          </div>

          <div className="auth-terms">
            Bằng cách đăng ký, bạn đồng ý với{' '}
            <button type="button" className="auth-link-btn" onClick={() => showToast('Điều khoản dịch vụ đang được cập nhật!')}>
              Điều khoản dịch vụ
            </button>{' '}
            và{' '}
            <button type="button" className="auth-link-btn" onClick={() => showToast('Chính sách bảo mật đang được cập nhật!')}>
              Chính sách bảo mật
            </button>
          </div>

          <button type="submit" className="auth-submit-btn" disabled={loading}>
            {loading ? <span className="btn-spinner" /> : null}
            {loading ? 'Đang tạo tài khoản...' : 'Tạo tài khoản'}
          </button>
        </form>

        <div className="auth-divider"><span>hoặc</span></div>

        <p className="auth-switch">
          Đã có tài khoản?{' '}
          <button type="button" className="auth-link-btn" onClick={goLogin}>
            Đăng nhập ngay
          </button>
        </p>
        <p className="auth-back">
          <button type="button" className="auth-link-btn" onClick={goHome}>
            ← Quay lại trang chủ
          </button>
        </p>
      </div>
    </div>
  );
}

// ════════════════════════════════════════════════════════════════
// TRANG CHỦ (HOME)
// ════════════════════════════════════════════════════════════════
function HomePage({ currentUser, onLogout, showToast, goLogin, goRegister }) {
  const [products, setProducts]     = useState([]);
  const [categories, setCategories] = useState([]);
  const [posts, setPosts]           = useState([]);
  const [postCategories, setPostCategories] = useState([]);
  const [loading, setLoading]       = useState(true);
  const [postsLoading, setPostsLoading] = useState(true);
  const [error, setError]           = useState(null);
  const [searchQuery, setSearchQuery] = useState('');
  const [activeTab, setActiveTab]   = useState(0);
  const [selectedPostCategory, setSelectedPostCategory] = useState(0); // 0 = Tất cả bài viết
  
  // Cart state
  const [cart, setCart] = useState(() => {
    try {
      return JSON.parse(localStorage.getItem('cms_cart')) || [];
    } catch {
      return [];
    }
  });

  // Save cart to local storage
  useEffect(() => {
    localStorage.setItem('cms_cart', JSON.stringify(cart));
  }, [cart]);

  const cartCount = cart.reduce((sum, item) => sum + item.quantity, 0);

  const [selectedProduct, setSelectedProduct] = useState(null);
  const [selectedPost, setSelectedPost]       = useState(null);
  const [activePage, setActivePage] = useState('home');

  const [ordersHistory, setOrdersHistory] = useState([]);
  const [ordersLoading, setOrdersLoading] = useState(false);
  const [profileTab, setProfileTab] = useState('info'); // info | orders

  // Checkout form state
  const [checkoutForm, setCheckoutForm] = useState({
    fullName: currentUser?.fullName || '',
    phone: '',
    address: '',
    notes: '',
    paymentMethod: 'COD'
  });

  // Pre-fill full name when current user changes
  useEffect(() => {
    if (currentUser) {
      setCheckoutForm(f => ({ ...f, fullName: currentUser.fullName || currentUser.username }));
    }
  }, [currentUser]);

  const [checkoutLoading, setCheckoutLoading] = useState(false);

  useEffect(() => {
    setLoading(true);
    fetch(`${API}/api/products?pageSize=1000`)
      .then(r => { if (!r.ok) throw new Error('Không thể tải sản phẩm.'); return r.json(); })
      .then(d => { 
        let items = [];
        if (Array.isArray(d)) {
          items = d;
        } else if (d && Array.isArray(d.data)) {
          items = d.data;
        } else if (d && Array.isArray(d.Data)) {
          items = d.Data;
        }
        setProducts(items); 
        setLoading(false); 
      })
      .catch(e => { setError(e.message); setLoading(false); });
  }, []);

  useEffect(() => {
    fetch(`${API}/api/products/categories`)
      .then(r => r.ok ? r.json() : [])
      .then(d => setCategories(d))
      .catch(() => {});
  }, []);

  useEffect(() => {
    fetch(`${API}/api/posts/categories`)
      .then(r => r.ok ? r.json() : [])
      .then(d => setPostCategories(d))
      .catch(() => {});
  }, []);

  useEffect(() => {
    setPostsLoading(true);
    fetch(`${API}/api/posts`)
      .then(r => r.ok ? r.json() : [])
      .then(d => { setPosts(d); setPostsLoading(false); })
      .catch(() => setPostsLoading(false));
  }, []);

  // Banner state
  const [banners, setBanners] = useState([]);
  const [bannerIndex, setBannerIndex] = useState(0);

  useEffect(() => {
    fetch(`${API}/api/banners`)
      .then(r => r.ok ? r.json() : [])
      .then(d => setBanners(d))
      .catch(() => {});
  }, []);

  // Auto-slide banner mỗi 4 giây
  useEffect(() => {
    if (banners.length <= 1) return;
    const timer = setInterval(() => {
      setBannerIndex(prev => (prev + 1) % banners.length);
    }, 4000);
    return () => clearInterval(timer);
  }, [banners.length]);

  // Load orders history
  useEffect(() => {
    if (activePage === 'profile' && currentUser) {
      setOrdersLoading(true);
      fetch(`${API}/api/orders/history?username=${currentUser.username}`)
        .then(r => r.ok ? r.json() : [])
        .then(d => { setOrdersHistory(d); setOrdersLoading(false); })
        .catch(() => setOrdersLoading(false));
    }
  }, [activePage, currentUser]);

  const addToCart = (product, e) => {
    e && e.stopPropagation();
    if (!currentUser) {
      showToast('Vui lòng đăng nhập để mua hàng!');
      goLogin();
      return;
    }
    setCart(prev => {
      const existing = prev.find(item => item.id === product.id);
      if (existing) {
        return prev.map(item => item.id === product.id ? { ...item, quantity: item.quantity + 1 } : item);
      } else {
        return [...prev, {
          id: product.id,
          name: product.name,
          price: product.price,
          imageUrl: product.imageUrl,
          quantity: 1
        }];
      }
    });
    showToast(`✓ Đã thêm "${product.name}" vào giỏ hàng!`);
  };

  const updateCartQuantity = (productId, change) => {
    setCart(prev => {
      return prev.map(item => {
        if (item.id === productId) {
          const newQty = item.quantity + change;
          return newQty > 0 ? { ...item, quantity: newQty } : item;
        }
        return item;
      });
    });
  };

  const removeFromCart = (productId, e) => {
    e && e.stopPropagation();
    setCart(prev => prev.filter(item => item.id !== productId));
    showToast('Đã xóa sản phẩm khỏi giỏ hàng.');
  };

  // State to hold order ID for payment success view
  const [successOrderId, setSuccessOrderId] = useState(null);

  const handleCheckout = async (e) => {
    e.preventDefault();
    if (!checkoutForm.fullName.trim() || !checkoutForm.phone.trim() || !checkoutForm.address.trim()) {
      showToast('⚠️ Vui lòng điền đầy đủ họ tên, số điện thoại và địa chỉ.');
      return;
    }
    setCheckoutLoading(true);
    try {
      const res = await fetch(`${API}/api/orders/checkout`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({
          username: currentUser?.username,
          fullName: checkoutForm.fullName,
          phone: checkoutForm.phone,
          address: checkoutForm.address,
          notes: checkoutForm.notes,
          paymentMethod: checkoutForm.paymentMethod,
          items: cart.map(item => ({ productId: item.id, quantity: item.quantity }))
        })
      });
      const data = await res.json();
      if (!res.ok) {
        showToast(`⚠️ ${data.message || 'Đặt hàng thất bại.'}`);
        return;
      }
      
      setSuccessOrderId(data.orderId || 'NEW');
      if (checkoutForm.paymentMethod === 'BankTransfer') {
        showToast('🎉 Đặt hàng thành công! Vui lòng chuyển khoản để hoàn tất.');
        setActivePage('payment-success');
      } else {
        showToast('🎉 Đặt hàng thành công! Đơn hàng đang được chờ duyệt.');
        setActivePage('home');
      }

      setCart([]);
      setCheckoutForm(f => ({ ...f, phone: '', address: '', notes: '', paymentMethod: 'COD' }));
    } catch {
      showToast('⚠️ Lỗi kết nối đến máy chủ. Vui lòng thử lại.');
    } finally {
      setCheckoutLoading(false);
    }
  };


  const filteredProducts = products.filter(p => {
    const matchSearch = p.name.toLowerCase().includes(searchQuery.toLowerCase()) ||
      (p.description && p.description.toLowerCase().includes(searchQuery.toLowerCase()));
    const matchTab = activeTab === 0 || p.categoryProductId === activeTab;
    return matchSearch && matchTab;
  });

  const goShop = (e) => { e && e.preventDefault(); setActivePage('shop'); window.scrollTo({ top: 0, behavior: 'smooth' }); };
  const goBlog = (e) => { e && e.preventDefault(); setActivePage('blog'); window.scrollTo({ top: 0, behavior: 'smooth' }); };

  return (
    <>
      {/* ── TOP BAR ──────────────────────────────────────────── */}
      <div className="top-bar">
        <div className="inner">
          <div className="top-bar-left">
            <span><PhoneIcon /> 090.xxxx.xxxx</span>
            <span><MailIcon /> support@DiepCMS.net</span>
          </div>
          <div className="top-bar-right">
            {currentUser ? (
              <>
                <UserIcon />
                <a href="#!" onClick={(e) => { e.preventDefault(); setActivePage('profile'); }} title="Xem trang cá nhân" style={{ color: '#e5e7eb', fontWeight: 600, display: 'flex', alignItems: 'center', gap: '4px' }}>
                  {currentUser.fullName || currentUser.username}
                </a>
                <span className="sep">|</span>
                <button className="tb-logout-btn" onClick={onLogout}>
                  <LogoutIcon /> Đăng xuất
                </button>
              </>
            ) : (
              <>
                <UserIcon />
                <a href="#login" onClick={(e) => { e.preventDefault(); goLogin(); }}>Đăng nhập</a>
                <span className="sep">|</span>
                <a href="#register" className="tb-btn" onClick={(e) => { e.preventDefault(); goRegister(); }}>Đăng ký</a>
              </>
            )}
          </div>
        </div>
      </div>

      {/* ── HEADER ───────────────────────────────────────────── */}
      <header className="main-header">
        <div className="header-inner">
          <a href="/" className="logo" onClick={(e) => { e.preventDefault(); setActivePage('home'); }}>
            DiepCMS<span>.Fashion</span>
          </a>
          <div className="header-search">
            <input
              type="text"
              placeholder="Tìm kiếm sản phẩm, thương hiệu..."
              value={searchQuery}
              onChange={e => setSearchQuery(e.target.value)}
              onFocus={goShop}
            />
            <button onClick={goShop}><SearchIcon /></button>
          </div>
          <div className="cart-btn" onClick={() => {
            if (!currentUser) { showToast('Vui lòng đăng nhập để xem giỏ hàng!'); goLogin(); return; }
            setActivePage('cart');
          }}>
            <CartIcon />
            {cartCount > 0 && <span className="cart-badge">{cartCount}</span>}
          </div>
        </div>
      </header>

      {/* ── NAV ──────────────────────────────────────────────── */}
      <nav className="main-nav">
        <div className="inner">
          {[
            { id: 'home', label: 'Trang Chủ' },
            { id: 'shop', label: 'Cửa Hàng'  },
            { id: 'blog', label: 'Tin Tức / Blog' },
            { id: 'about', label: 'Về Chúng Tôi' },
            ...(currentUser ? [{ id: 'profile', label: 'Tài Khoản' }] : [])
          ].map(item => (
            <a key={item.id} href={`#${item.id}`} className={`nav-link ${activePage === item.id || (item.id === 'blog' && activePage === 'post-detail') ? 'active' : ''}`}
              onClick={(e) => {
                e.preventDefault();
                setActivePage(item.id);
                if (item.id === 'shop')  goShop();
                if (item.id === 'blog')  goBlog();
                if (item.id === 'about') showToast('Trang Về Chúng Tôi đang cập nhật!');
              }}>
              {item.label}
            </a>
          ))}
        </div>
      </nav>

      {/* ── BANNER SLIDESHOW ──────────────────────────────────── */}
      {activePage === 'home' && (
        banners.length > 0 ? (
          <div className="banner-slideshow">
            {banners.map((b, idx) => (
              <div key={b.id} className={`banner-slide ${idx === bannerIndex ? 'active' : ''}`}>
                <img src={getImgUrl(b.imageUrl)} alt={b.title}
                  onError={e => { e.target.src = 'https://placehold.co/1200x400/1a1a2e/ffffff?text=DiepCMS+Fashion'; }} />
                <div className="banner-overlay">
                  <h2>{b.title}</h2>
                  {b.description && <p>{b.description}</p>}
                  {currentUser && (
                    <p style={{ marginTop: '6px', fontSize: '14px', opacity: 0.9 }}>
                      Xin chào, {currentUser.fullName || currentUser.username}! 👋
                    </p>
                  )}
                </div>
              </div>
            ))}
            {banners.length > 1 && (
              <>
                <button className="banner-arrow left" onClick={() => setBannerIndex(prev => (prev - 1 + banners.length) % banners.length)}>‹</button>
                <button className="banner-arrow right" onClick={() => setBannerIndex(prev => (prev + 1) % banners.length)}>›</button>
                <div className="banner-dots">
                  {banners.map((_, idx) => (
                    <span key={idx} className={`dot ${idx === bannerIndex ? 'active' : ''}`} onClick={() => setBannerIndex(idx)} />
                  ))}
                </div>
              </>
            )}
          </div>
        ) : (
          <div className="hero">
            <h1>DiepCMS.Fashion — Thời Trang Phong Cách Việt</h1>
            <p>Khám phá hàng ngàn sản phẩm thời trang chất lượng, cập nhật xu hướng mới nhất</p>
            {currentUser && (
              <p style={{ marginTop: '8px', color: '#1a56db', fontWeight: 600 }}>
                Xin chào, {currentUser.fullName || currentUser.username}! 👋
              </p>
            )}
          </div>
        )
      )}

      {/* ── TABS DANH MỤC ────────────────────────────────────── */}
      {(activePage === 'home' || activePage === 'shop') && (
        <div className="category-tabs" id="shop-section">
          <div className="inner">
            <button className={`tab-btn ${activeTab === 0 ? 'active' : ''}`} onClick={() => setActiveTab(0)}>
              <GridIcon /> TẤT CẢ SẢN PHẨM
            </button>
            {categories.map(cat => (
              <button key={cat.id} className={`tab-btn ${activeTab === cat.id ? 'active' : ''}`} onClick={() => setActiveTab(cat.id)}>
                {cat.name.toUpperCase()}
              </button>
            ))}
          </div>
        </div>
      )}

      {/* ── MAIN CONTENT ─────────────────────────────────────── */}
      <main className="main-content">
        <div className="container">

          {/* 1. SHOP / PRODUCTS VIEW */}
          {(activePage === 'home' || activePage === 'shop') && (
            <>
              <div className="section-title">
                <h2>{activePage === 'home' ? 'Sản Phẩm Nổi Bật' : 'Cửa Hàng'}</h2>
                {activePage === 'home' && <a href="#!" onClick={goShop}>Hiển thị tất cả sản phẩm →</a>}
              </div>

              {loading ? (
                <div className="spinner-wrap"><div className="spinner" /><p>Đang tải sản phẩm...</p></div>
              ) : error ? (
                <div className="error-box"><p>⚠️ {error}</p><br/><button className="btn-detail" style={{width:'auto',padding:'8px 20px'}} onClick={() => window.location.reload()}>Thử lại</button></div>
              ) : filteredProducts.length === 0 ? (
                <div className="empty-box">{searchQuery ? `Không tìm thấy sản phẩm nào khớp với "${searchQuery}"` : 'Chưa có sản phẩm nào trong danh mục này.'}</div>
              ) : (
                <div className="products-grid">
                  {filteredProducts.map((p, idx) => (
                    <div className="product-card" key={p.id}>
                      <div className="product-img-wrap">
                        <img src={getImgUrl(p.imageUrl)} alt={p.name} loading="lazy"
                          onError={e => { e.target.src = 'https://placehold.co/400x530/f3f4f6/9ca3af?text=No+Image'; }} />
                        {idx % 5 === 0 && <span className="badge">BÁN CHẠY</span>}
                        {idx % 7 === 2 && <span className="badge sale">COMBO</span>}
                        {idx % 9 === 4 && <span className="badge new">MỚI</span>}
                      </div>
                      <div className="product-body">
                        <div className="product-name" title={p.name}>{p.name}</div>
                        <div className="product-price">{fmtPrice(p.price)}</div>
                        <div className="product-actions">
                          <button className="btn-detail" onClick={() => setSelectedProduct(p)}>Chi tiết</button>
                          <button className="btn-buy" disabled={p.stockQuantity <= 0}
                            onClick={(e) => {
                              addToCart(p, e);
                            }}>
                            {p.stockQuantity > 0 ? '🛒 Mua ngay' : 'Hết hàng'}
                          </button>
                        </div>
                      </div>
                    </div>
                  ))}
                </div>
              )}
            </>
          )}

          {/* 2. BLOG PREVIEW VIEW (ON HOME PAGE) */}
          {activePage === 'home' && (
            <section className="posts-section" id="blog-section">
              <div className="section-title">
                <h2>Xu Hướng Thời Trang</h2>
                <a href="#!" onClick={goBlog}>Xem tất cả bài viết →</a>
              </div>
              <p style={{ color: 'var(--text-muted)', fontSize: '13px', marginBottom: '20px', marginTop: '-12px' }}>
                Cập nhật những xu hướng mới nhất được biên tập bởi DiepCMS
              </p>
              {postsLoading ? (
                <div className="spinner-wrap"><div className="spinner" /></div>
              ) : posts.length === 0 ? (
                <div className="empty-box">Chưa có bài viết nào.</div>
              ) : (
                <div className="posts-grid">
                  {posts.slice(0, 3).map(post => (
                    <div className="post-card" key={post.id} style={{ cursor: 'pointer' }} onClick={() => { setSelectedPost(post); setActivePage('post-detail'); }}>
                      <div className="post-img-wrap">
                        <img src={getImgUrl(post.imageUrl)} alt={post.title} loading="lazy"
                          onError={e => { e.target.src = 'https://placehold.co/600x360/e0eaff/1a56db?text=Blog'; }} />
                      </div>
                      <div className="post-body">
                        <div className="post-meta">
                          <span className="post-category-tag">{post.categoryName || 'Thời trang'}</span>
                          <span>{fmtDate(post.createdDate)}</span>
                        </div>
                        <div className="post-title">{post.title}</div>
                        <div className="post-desc">
                          {post.content?.replace(/<[^>]+>/g, '').slice(0, 120) || 'Khám phá xu hướng thời trang mới nhất từ DiepCMS.Fashion.'}
                        </div>
                        <span className="read-more">
                          Đọc bài viết →
                        </span>
                      </div>
                    </div>
                  ))}
                </div>
              )}
            </section>
          )}

          {/* 2.1 FULL BLOG VIEW (TRANG TIN TỨC / BLOG) */}
          {activePage === 'blog' && (
            <div className="blog-page">
              <div className="blog-banner">
                <h1>Tạp Chí Thời Trang DiepCMS</h1>
                <p>Cập nhật những xu hướng phong cách và mẹo vặt hữu ích mỗi ngày</p>
              </div>

              <div className="blog-layout">
                {/* Sidebar */}
                <div className="blog-sidebar">
                  <div className="blog-sidebar-title">
                    <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2" width="18" height="18" style={{marginRight: 6}}><path d="M4 19.5A2.5 2.5 0 0 1 6.5 17H20"></path><path d="M6.5 2H20v20H6.5A2.5 2.5 0 0 1 4 19.5v-15A2.5 2.5 0 0 1 6.5 2z"></path></svg>
                    Chủ Đề Đang Hot
                  </div>
                  <div className="blog-sidebar-list">
                    <div className={`blog-sidebar-item ${selectedPostCategory === 0 ? 'active' : ''}`} onClick={() => setSelectedPostCategory(0)}>
                      <i className="arrow">›</i> Tất cả bài viết
                    </div>
                    {postCategories.map(cat => (
                      <div key={cat.id} className={`blog-sidebar-item ${selectedPostCategory === cat.id ? 'active' : ''}`} onClick={() => setSelectedPostCategory(cat.id)}>
                        <i className="arrow">›</i> {cat.name}
                      </div>
                    ))}
                  </div>
                </div>

                {/* Main Content */}
                <div className="blog-main">
                  {postsLoading ? (
                    <div className="spinner-wrap"><div className="spinner" /></div>
                  ) : posts.length === 0 ? (
                    <div className="empty-box">Chưa có bài viết nào.</div>
                  ) : (
                    <div className="blog-grid">
                      {posts.filter(p => selectedPostCategory === 0 || p.categoryId === selectedPostCategory).map(post => (
                        <div className="post-card" key={post.id} onClick={() => { setSelectedPost(post); setActivePage('post-detail'); }}>
                          <div className="post-image-wrapper">
                            <img className="post-image" src={getImgUrl(post.imageUrl)} alt={post.title} loading="lazy"
                              onError={e => { e.target.src = 'https://placehold.co/600x360/e0eaff/1a56db?text=Blog'; }} />
                          </div>
                          <div className="post-content">
                            <div className="post-meta">
                              <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2" width="14" height="14"><rect x="3" y="4" width="18" height="18" rx="2" ry="2"></rect><line x1="16" y1="2" x2="16" y2="6"></line><line x1="8" y1="2" x2="8" y2="6"></line><line x1="3" y1="10" x2="21" y2="10"></line></svg>
                              <span>{fmtDate(post.createdDate)}</span>
                              <span style={{ color: 'var(--primary)', fontWeight: 500 }}>{post.categoryName || 'Thời trang'}</span>
                            </div>
                            <h3 className="post-title">{post.title}</h3>
                            <div className="post-excerpt">
                              {post.content?.replace(/<[^>]+>/g, '').slice(0, 150) + '...'}
                            </div>
                            <div className="post-readmore">
                              Đọc bài viết
                              <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2" width="14" height="14"><line x1="5" y1="12" x2="19" y2="12"></line><polyline points="12 5 19 12 12 19"></polyline></svg>
                            </div>
                          </div>
                        </div>
                      ))}
                    </div>
                  )}
                </div>
              </div>
            </div>
          )}

          {/* 3. POST DETAIL VIEW */}
          {activePage === 'post-detail' && selectedPost && (
            <div className="post-detail-container" style={{ maxWidth: '800px', margin: '0 auto', padding: '20px 0' }}>
              <button className="btn-detail" style={{ width: 'auto', padding: '6px 16px', marginBottom: '20px' }} onClick={() => { setActivePage('blog'); setSelectedPost(null); }}>
                ← Quay lại trang tin tức
              </button>
              <article>
                <div style={{ display: 'flex', gap: '10px', alignItems: 'center', marginBottom: '12px' }}>
                  <span className="post-category-tag" style={{ fontSize: '12px', padding: '4px 10px' }}>{selectedPost.categoryName || 'Thời trang'}</span>
                  <span style={{ fontSize: '13px', color: 'var(--text-muted)' }}>{fmtDate(selectedPost.createdDate)}</span>
                </div>
                <h1 style={{ fontSize: '32px', fontWeight: '800', color: 'var(--text-dark)', marginBottom: '24px', lineHeight: '1.25' }}>
                  {selectedPost.title}
                </h1>
                <div style={{ borderRadius: '12px', overflow: 'hidden', marginBottom: '30px', maxHeight: '450px' }}>
                  <img src={getImgUrl(selectedPost.imageUrl)} alt={selectedPost.title} style={{ width: '100%', height: '100%', objectFit: 'cover' }}
                    onError={e => { e.target.src = 'https://placehold.co/600x360/e0eaff/1a56db?text=Blog'; }} />
                </div>
                <div className="post-content-body" style={{ fontSize: '15px', lineHeight: '1.8', color: 'var(--text-main)' }}
                  dangerouslySetInnerHTML={{ __html: selectedPost.content }} />
              </article>
            </div>
          )}

          {/* 4. CART VIEW */}
          {activePage === 'cart' && (
            <div className="cart-page-container" style={{ padding: '20px 0' }}>
              <div className="section-title">
                <h2>Giỏ Hàng Của Bạn</h2>
                <a href="#!" onClick={() => setActivePage('home')}>← Quay lại mua sắm</a>
              </div>

              {cart.length === 0 ? (
                <div className="empty-box" style={{ padding: '80px 0' }}>
                  <p style={{ fontSize: '18px', marginBottom: '20px' }}>Giỏ hàng của bạn đang trống.</p>
                  <button className="btn-detail" style={{ width: 'auto', padding: '10px 24px' }} onClick={() => setActivePage('home')}>
                    Khám phá sản phẩm ngay
                  </button>
                </div>
              ) : (
                <div className="cart-grid" style={{ display: 'grid', gridTemplateColumns: '1.6fr 1fr', gap: '30px', alignItems: 'start' }}>
                  {/* Cart Items */}
                  <div className="cart-items-list" style={{ background: '#fff', borderRadius: '12px', border: '1px solid var(--border)', padding: '20px', display: 'flex', flexDirection: 'column', gap: '16px' }}>
                    {cart.map(item => (
                      <div key={item.id} className="cart-item" style={{ display: 'flex', gap: '16px', alignItems: 'center', paddingBottom: '16px', borderBottom: '1px solid #f3f4f6' }}>
                        <img src={getImgUrl(item.imageUrl)} alt={item.name} style={{ width: '70px', height: '90px', objectFit: 'cover', borderRadius: '6px' }}
                          onError={e => { e.target.src = 'https://placehold.co/400x530/f3f4f6/9ca3af?text=No+Image'; }} />
                        <div style={{ flex: 1 }}>
                          <div style={{ fontWeight: '600', fontSize: '14px', color: 'var(--text-dark)', marginBottom: '4px' }}>{item.name}</div>
                          <div style={{ color: 'var(--danger)', fontWeight: '700', fontSize: '13px' }}>{fmtPrice(item.price)}</div>
                        </div>
                        {/* Quantity Controls */}
                        <div style={{ display: 'flex', alignItems: 'center', border: '1px solid #d1d5db', borderRadius: '6px', overflow: 'hidden' }}>
                          <button style={{ border: 'none', background: '#f3f4f6', width: '28px', height: '28px', cursor: 'pointer', fontWeight: 'bold' }} onClick={() => updateCartQuantity(item.id, -1)}>-</button>
                          <span style={{ width: '32px', textAlign: 'center', fontSize: '13px', fontWeight: '600' }}>{item.quantity}</span>
                          <button style={{ border: 'none', background: '#f3f4f6', width: '28px', height: '28px', cursor: 'pointer', fontWeight: 'bold' }} onClick={() => updateCartQuantity(item.id, 1)}>+</button>
                        </div>
                        {/* Subtotal */}
                        <div style={{ width: '90px', textAlign: 'right', fontWeight: '700', fontSize: '14px', color: 'var(--text-dark)' }}>
                          {fmtPrice(item.price * item.quantity)}
                        </div>
                        {/* Remove */}
                        <button style={{ border: 'none', background: 'none', cursor: 'pointer', color: 'var(--text-muted)' }} onClick={(e) => removeFromCart(item.id, e)} title="Xóa sản phẩm">
                          <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2" width="18" height="18"><polyline points="3 6 5 6 21 6"/><path d="M19 6v14a2 2 0 01-2 2H7a2 2 0 01-2-2V6m3 0V4a2 2 0 012-2h4a2 2 0 012 2v2"/><line x1="10" y1="11" x2="10" y2="17"/><line x1="14" y1="11" x2="14" y2="17"/></svg>
                        </button>
                      </div>
                    ))}
                    <div style={{ display: 'flex', justifyContent: 'space-between', fontWeight: '800', fontSize: '16px', paddingTop: '10px', color: 'var(--text-dark)' }}>
                      <span>Tổng tiền hàng:</span>
                      <span style={{ color: 'var(--danger)', fontSize: '18px' }}>
                        {fmtPrice(cart.reduce((sum, item) => sum + item.price * item.quantity, 0))}
                      </span>
                    </div>
                  </div>

                  {/* Checkout Form */}
                  <div className="checkout-card" style={{ background: '#fff', borderRadius: '12px', border: '1px solid var(--border)', padding: '24px', boxShadow: 'var(--shadow-sm)' }}>
                    <h3 style={{ fontSize: '16px', fontWeight: '700', color: 'var(--text-dark)', marginBottom: '16px', borderBottom: '2px solid var(--primary)', paddingBottom: '8px' }}>
                      THÔNG TIN GIAO HÀNG
                    </h3>
                    <form onSubmit={handleCheckout} style={{ display: 'flex', flexDirection: 'column', gap: '14px' }}>
                      <div className="field-group">
                        <label>Họ và tên người nhận</label>
                        <input type="text" required placeholder="Nhập họ và tên..." value={checkoutForm.fullName}
                          onChange={e => setCheckoutForm(f => ({ ...f, fullName: e.target.value }))} />
                      </div>
                      <div className="field-group">
                        <label>Số điện thoại</label>
                        <input type="tel" required placeholder="Nhập số điện thoại..." value={checkoutForm.phone}
                          onChange={e => setCheckoutForm(f => ({ ...f, phone: e.target.value }))} />
                      </div>
                      <div className="field-group">
                        <label>Địa chỉ nhận hàng</label>
                        <input type="text" required placeholder="Nhà số, tên đường, phường/xã, quận/huyện..." value={checkoutForm.address}
                          onChange={e => setCheckoutForm(f => ({ ...f, address: e.target.value }))} />
                      </div>
                      <div className="field-group">
                        <label>Phương thức thanh toán</label>
                        <div style={{display: 'flex', flexDirection: 'column', gap: '10px', marginTop: '4px'}}>
                          <label style={{display: 'flex', alignItems: 'center', gap: '8px', cursor: 'pointer', background: '#f9fafb', padding: '10px', borderRadius: '6px', border: checkoutForm.paymentMethod === 'COD' ? '1px solid var(--primary)' : '1px solid var(--border)'}}>
                            <input type="radio" name="paymentMethod" value="COD" checked={checkoutForm.paymentMethod === 'COD'} onChange={e => setCheckoutForm(f => ({ ...f, paymentMethod: e.target.value }))} />
                            💵 Thanh toán khi nhận hàng (COD)
                          </label>
                          <label style={{display: 'flex', alignItems: 'center', gap: '8px', cursor: 'pointer', background: '#f9fafb', padding: '10px', borderRadius: '6px', border: checkoutForm.paymentMethod === 'BankTransfer' ? '1px solid var(--primary)' : '1px solid var(--border)'}}>
                            <input type="radio" name="paymentMethod" value="BankTransfer" checked={checkoutForm.paymentMethod === 'BankTransfer'} onChange={e => setCheckoutForm(f => ({ ...f, paymentMethod: e.target.value }))} />
                            🏦 Chuyển khoản ngân hàng
                          </label>
                        </div>
                      </div>
                      <div className="field-group">
                        <label>Ghi chú đơn hàng (nếu có)</label>
                        <input type="text" placeholder="Ví dụ: Giao giờ hành chính..." value={checkoutForm.notes}
                          onChange={e => setCheckoutForm(f => ({ ...f, notes: e.target.value }))} />
                      </div>
                      <button type="submit" className="modal-add-btn" style={{ marginTop: '10px', height: '45px' }} disabled={checkoutLoading}>
                        {checkoutLoading ? <span className="btn-spinner" /> : null}
                        {checkoutLoading ? 'Đang xử lý đặt hàng...' : '🛒 HOÀN TẤT ĐẶT HÀNG'}
                      </button>
                    </form>
                  </div>
                </div>
              )}
            </div>
          )}

          {/* 5. PAYMENT SUCCESS VIEW */}
          {activePage === 'payment-success' && (
            <div className="payment-success-container" style={{ padding: '40px 0', textAlign: 'center' }}>
              <div style={{ fontSize: '48px', marginBottom: '16px' }}>🎉</div>
              <h2 style={{ fontSize: '24px', color: 'var(--text-dark)', marginBottom: '8px' }}>Đặt hàng thành công!</h2>
              <p style={{ color: 'var(--text-muted)', marginBottom: '32px' }}>Cảm ơn bạn đã mua sắm tại DiepCMS.Fashion. Đơn hàng <strong>#{successOrderId}</strong> của bạn đang chờ được xử lý.</p>
              
              <div style={{ background: '#fff', border: '1px solid var(--border)', borderRadius: '12px', padding: '32px', maxWidth: '400px', margin: '0 auto', boxShadow: 'var(--shadow-sm)' }}>
                <h3 style={{ fontSize: '18px', color: 'var(--primary)', marginBottom: '16px', fontWeight: '700' }}>HƯỚNG DẪN THANH TOÁN</h3>
                <p style={{ fontSize: '14px', marginBottom: '16px', lineHeight: '1.6' }}>Vui lòng quét mã QR bên dưới hoặc chuyển khoản theo thông tin để hoàn tất đơn hàng.</p>
                
                <div style={{ background: '#f3f4f6', padding: '16px', borderRadius: '8px', marginBottom: '20px' }}>
                  <img src="https://api.vietqr.io/image/970436-0123456789-Q4z3qFh.jpg?accountName=TRAN%20TAN%20DIEP&amount=0&addInfo=Thanh%20toan%20don%20hang" alt="QR Code" style={{ width: '200px', height: '200px', mixBlendMode: 'multiply' }} />
                </div>
                
                <div style={{ textAlign: 'left', fontSize: '14px', lineHeight: '1.8' }}>
                  <div><strong>Ngân hàng:</strong> Vietcombank (VCB)</div>
                  <div><strong>Số tài khoản:</strong> 0123456789</div>
                  <div><strong>Chủ tài khoản:</strong> TRAN TAN DIEP</div>
                  <div><strong>Nội dung CK:</strong> Thanh toan don hang {successOrderId}</div>
                </div>
              </div>
              
              <div style={{ marginTop: '32px' }}>
                <button className="btn-detail" style={{ width: 'auto', padding: '10px 24px' }} onClick={() => setActivePage('home')}>
                  ← Quay lại trang chủ
                </button>
              </div>
            </div>
          )}

          {/* 6. PROFILE / ORDER HISTORY VIEW */}
          {activePage === 'profile' && currentUser && (
            <div className="profile-page-container" style={{ padding: '40px 0' }}>
              <div className="profile-layout" style={{ display: 'grid', gridTemplateColumns: '260px 1fr', gap: '30px' }}>
                
                {/* Sidebar */}
                <div className="profile-sidebar" style={{ background: '#fff', border: '1px solid var(--border)', borderRadius: '12px', padding: '24px', alignSelf: 'start', boxShadow: 'var(--shadow-sm)' }}>
                  <div style={{ textAlign: 'center', marginBottom: '30px' }}>
                    <div style={{ width: '80px', height: '80px', background: 'var(--primary)', color: '#fff', borderRadius: '50%', display: 'flex', alignItems: 'center', justifyContent: 'center', fontSize: '32px', fontWeight: 'bold', margin: '0 auto 12px' }}>
                      {(currentUser.fullName || currentUser.username).charAt(0).toUpperCase()}
                    </div>
                    <div style={{ fontWeight: '700', fontSize: '18px', color: 'var(--text-dark)' }}>{currentUser.fullName || currentUser.username}</div>
                    <div style={{ fontSize: '13px', color: 'var(--text-muted)', marginTop: '4px' }}>Khách hàng thân thiết</div>
                  </div>
                  
                  <div className="profile-nav" style={{ display: 'flex', flexDirection: 'column', gap: '8px' }}>
                    <button style={{ background: profileTab === 'info' ? 'var(--primary)' : 'transparent', color: profileTab === 'info' ? '#fff' : 'var(--text-dark)', border: 'none', borderRadius: '8px', padding: '12px 16px', textAlign: 'left', fontWeight: '600', cursor: 'pointer', transition: 'all 0.2s' }} onClick={() => setProfileTab('info')}>
                      👤 Thông tin tài khoản
                    </button>
                    <button style={{ background: profileTab === 'orders' ? 'var(--primary)' : 'transparent', color: profileTab === 'orders' ? '#fff' : 'var(--text-dark)', border: 'none', borderRadius: '8px', padding: '12px 16px', textAlign: 'left', fontWeight: '600', cursor: 'pointer', transition: 'all 0.2s' }} onClick={() => setProfileTab('orders')}>
                      📦 Lịch sử mua hàng
                    </button>
                    <button style={{ background: 'transparent', color: 'var(--danger)', border: 'none', borderRadius: '8px', padding: '12px 16px', textAlign: 'left', fontWeight: '600', cursor: 'pointer', marginTop: '16px' }} onClick={onLogout}>
                      🚪 Đăng xuất
                    </button>
                  </div>
                </div>

                {/* Main Content */}
                <div className="profile-content">
                  {profileTab === 'info' && (
                    <div style={{ background: '#fff', border: '1px solid var(--border)', borderRadius: '12px', padding: '32px', boxShadow: 'var(--shadow-sm)' }}>
                      <h2 style={{ fontSize: '20px', fontWeight: '700', color: 'var(--text-dark)', marginBottom: '24px', borderBottom: '2px solid var(--primary)', paddingBottom: '12px', display: 'inline-block' }}>
                        Thông Tin Của Tôi
                      </h2>
                      
                      <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: '20px', maxWidth: '600px' }}>
                        <div>
                          <label style={{ display: 'block', fontSize: '13px', color: 'var(--text-muted)', marginBottom: '8px' }}>Họ và tên</label>
                          <div style={{ padding: '12px 16px', background: '#f9fafb', borderRadius: '8px', border: '1px solid var(--border)', fontWeight: '500' }}>
                            {currentUser.fullName || 'Chưa cập nhật'}
                          </div>
                        </div>
                        <div>
                          <label style={{ display: 'block', fontSize: '13px', color: 'var(--text-muted)', marginBottom: '8px' }}>Tên đăng nhập</label>
                          <div style={{ padding: '12px 16px', background: '#f9fafb', borderRadius: '8px', border: '1px solid var(--border)', fontWeight: '500' }}>
                            {currentUser.username}
                          </div>
                        </div>
                        <div style={{ gridColumn: '1 / -1' }}>
                          <label style={{ display: 'block', fontSize: '13px', color: 'var(--text-muted)', marginBottom: '8px' }}>Địa chỉ giao hàng mặc định</label>
                          <div style={{ padding: '12px 16px', background: '#f9fafb', borderRadius: '8px', border: '1px solid var(--border)', fontWeight: '500', color: currentUser.address ? 'inherit' : 'var(--text-muted)' }}>
                            {currentUser.address || 'Bạn chưa thiết lập địa chỉ.'}
                          </div>
                        </div>
                      </div>
                      
                      <button className="btn-detail" style={{ width: 'auto', padding: '10px 24px', marginTop: '24px' }} onClick={() => showToast('Tính năng sửa thông tin đang được cập nhật!')}>
                        Sửa thông tin
                      </button>
                    </div>
                  )}

                  {profileTab === 'orders' && (
                    <>
                      <h2 style={{ fontSize: '20px', fontWeight: '700', color: 'var(--text-dark)', marginBottom: '24px', borderBottom: '2px solid var(--primary)', paddingBottom: '12px', display: 'inline-block' }}>
                        Lịch Sử Đơn Hàng
                      </h2>
                      
                      {ordersLoading ? (
                        <div className="spinner-wrap" style={{ padding: '40px 0' }}><div className="spinner" /><p>Đang tải lịch sử...</p></div>
                      ) : ordersHistory.length === 0 ? (
                        <div className="empty-box" style={{ padding: '60px 0', background: '#fff', border: '1px solid var(--border)', borderRadius: '12px' }}>
                          <p style={{ fontSize: '16px', marginBottom: '20px' }}>Bạn chưa có đơn hàng nào.</p>
                          <button className="btn-detail" style={{ width: 'auto', padding: '10px 24px' }} onClick={() => setActivePage('shop')}>
                            Bắt đầu mua sắm ngay
                          </button>
                        </div>
                      ) : (
                        <div className="orders-list" style={{ display: 'flex', flexDirection: 'column', gap: '24px' }}>
                          {ordersHistory.map(o => (
                            <div key={o.id} className="order-card" style={{ background: '#fff', border: '1px solid var(--border)', borderRadius: '12px', padding: '24px', boxShadow: 'var(--shadow-sm)' }}>
                              <div style={{ display: 'flex', justifyContent: 'space-between', borderBottom: '1px solid #f3f4f6', paddingBottom: '16px', marginBottom: '16px' }}>
                                <div>
                                  <div style={{ fontSize: '16px', fontWeight: '700', color: 'var(--text-dark)' }}>Đơn hàng #{o.id}</div>
                                  <div style={{ fontSize: '13px', color: 'var(--text-muted)', marginTop: '4px' }}>
                                    {o.status === 0 ? '⏳ Chờ duyệt' : o.status === 1 ? '🚚 Đang giao' : '✅ Đã hoàn thành'}
                                    <span style={{ margin: '0 8px' }}>|</span>
                                    {o.paymentMethod === 'COD' ? '💵 COD' : '🏦 Chuyển khoản'}
                                    <span style={{ margin: '0 8px' }}>|</span>
                                    {o.paymentStatus === 1 ? 'Thanh toán: Xong' : 'Thanh toán: Chưa'}
                                  </div>
                                </div>
                                <div style={{ textAlign: 'right' }}>
                                  <div style={{ fontSize: '13px', color: 'var(--text-muted)' }}>Tổng cộng</div>
                                  <div style={{ fontSize: '18px', fontWeight: '800', color: 'var(--danger)' }}>{fmtPrice(o.totalAmount)}</div>
                                </div>
                              </div>
                              
                              <div style={{ display: 'flex', flexDirection: 'column', gap: '16px' }}>
                                {o.items.map((item, idx) => (
                                  <div key={idx} style={{ display: 'flex', gap: '16px', alignItems: 'center' }}>
                                    <img src={getImgUrl(item.imageUrl)} alt={item.productName} style={{ width: '60px', height: '60px', objectFit: 'cover', borderRadius: '8px', border: '1px solid #eee' }} />
                                    <div style={{ flex: 1 }}>
                                      <div style={{ fontWeight: '600', fontSize: '14px', color: 'var(--text-dark)' }}>{item.productName}</div>
                                      <div style={{ fontSize: '13px', color: 'var(--text-muted)', marginTop: '4px' }}>Số lượng: x{item.quantity}</div>
                                    </div>
                                    <div style={{ fontWeight: '600', fontSize: '15px', color: 'var(--text-dark)' }}>
                                      {fmtPrice(item.unitPrice)}
                                    </div>
                                  </div>
                                ))}
                              </div>
                            </div>
                          ))}
                        </div>
                      )}
                    </>
                  )}
                </div>
              </div>
            </div>
          )}

        </div>
      </main>

      {/* ── MODAL CHI TIẾT SẢN PHẨM ─────────────────────────── */}
      {selectedProduct && (
        <div className="modal-overlay" onClick={() => setSelectedProduct(null)}>
          <div className="modal-box" onClick={e => e.stopPropagation()}>
            <button className="modal-close-btn" onClick={() => setSelectedProduct(null)}>×</button>
            <div className="modal-grid">
              <div className="modal-img">
                <img src={getImgUrl(selectedProduct.imageUrl)} alt={selectedProduct.name}
                  onError={e => { e.target.src = 'https://placehold.co/400x530/f3f4f6/9ca3af?text=No+Image'; }} />
              </div>
              <div className="modal-info">
                <div className="modal-cat-label">{selectedProduct.categoryName || 'Sản phẩm'}</div>
                <div className="modal-name">{selectedProduct.name}</div>
                <div className="modal-price">{fmtPrice(selectedProduct.price)}</div>
                <div className="modal-divider" />
                <div className="modal-desc-label">Mô tả sản phẩm:</div>
                <div className="modal-desc-text">{selectedProduct.description || 'Sản phẩm thời trang cao cấp, chất liệu tốt, kiểu dáng hiện đại.'}</div>
                <div className="modal-stock">
                  Tình trạng:{' '}
                  {selectedProduct.stockQuantity > 0
                    ? <span className="in-stock">Còn hàng ({selectedProduct.stockQuantity} cái)</span>
                    : <span className="out-stock">Tạm hết hàng</span>}
                </div>
                <button className="modal-add-btn" disabled={selectedProduct.stockQuantity <= 0}
                  onClick={(e) => {
                    if (!currentUser) { showToast('Vui lòng đăng nhập để mua hàng!'); setSelectedProduct(null); goLogin(); return; }
                    addToCart(selectedProduct, e);
                    setSelectedProduct(null);
                  }}>
                  🛒 Thêm vào giỏ hàng
                </button>
                {!currentUser && (
                  <p style={{ textAlign: 'center', fontSize: '12px', color: 'var(--text-muted)', marginTop: '10px' }}>
                    <button className="auth-link-btn" onClick={() => { setSelectedProduct(null); goLogin(); }}>
                      Đăng nhập
                    </button>{' '}để mua hàng
                  </p>
                )}
              </div>
            </div>
          </div>
        </div>
      )}

      {/* ── FOOTER ───────────────────────────────────────────── */}
      <footer className="main-footer">
        <div className="container">
          <div className="footer-grid">
            <div>
              <div className="footer-logo">DiepCMS<span>.Fashion</span></div>
              <p className="footer-about">Thương hiệu thời trang hàng đầu Việt Nam, mang đến những sản phẩm chất lượng cao với phong cách hiện đại.</p>
            </div>
            <div className="footer-col">
              <h4>Chính Sách</h4>
              <ul>
                <li><a href="#!" onClick={e => { e.preventDefault(); showToast('Đang tải...'); }}>→ Chính sách giao hàng</a></li>
                <li><a href="#!" onClick={e => { e.preventDefault(); showToast('Đang tải...'); }}>→ Chính sách đổi trả</a></li>
                <li><a href="#!" onClick={e => { e.preventDefault(); showToast('Đang tải...'); }}>→ Bảo hành sản phẩm</a></li>
              </ul>
            </div>
            <div className="footer-col">
              <h4>Liên Hệ</h4>
              <p><MapPinIcon /> 123 Nguyễn Trãi, Quận 1, TP.HCM</p>
              <p><PhoneIcon /> 090.xxxx.xxxx</p>
              <p><MailIcon /> support@DiepCMS.net</p>
            </div>
          </div>
        </div>
        <div className="footer-bottom">
          <div className="container">© 2026 DiepCMS.Fashion. All Rights Reserved.</div>
        </div>
      </footer>
    </>
  );
}

// ════════════════════════════════════════════════════════════════
// ROOT APP
// ════════════════════════════════════════════════════════════════
export default function App() {
  const [page, setPage]           = useState('home'); // home | login | register | forgot
  const [currentUser, setCurrentUser] = useState(() => loadUser());
  const [toast, setToast]         = useState('');

  const showToast = useCallback((msg) => {
    setToast(msg);
    setTimeout(() => setToast(''), 3100);
  }, []);

  const handleLogin  = (user) => { setCurrentUser(user); saveUser(user); };
  const handleLogout = () => {
    clearUser();
    setCurrentUser(null);
    setPage('home');
    showToast('Đã đăng xuất. Hẹn gặp lại! 👋');
  };

  return (
    <div className="app-root">
      {toast && <div className="toast">{toast}</div>}

      {page === 'login' && (
        <LoginPage
          onLogin={handleLogin}
          goRegister={() => setPage('register')}
          goForgot={() => setPage('forgot')}
          goHome={() => setPage('home')}
          showToast={showToast}
        />
      )}
      {page === 'forgot' && (
        <ForgotPasswordPage
          goLogin={() => setPage('login')}
          goHome={() => setPage('home')}
          showToast={showToast}
        />
      )}
      {page === 'register' && (
        <RegisterPage
          onLogin={handleLogin}
          goLogin={() => setPage('login')}
          goHome={() => setPage('home')}
          showToast={showToast}
        />
      )}
      {page === 'home' && (
        <HomePage
          currentUser={currentUser}
          onLogout={handleLogout}
          showToast={showToast}
          goLogin={() => setPage('login')}
          goRegister={() => setPage('register')}
        />
      )}
    </div>
  );
}

