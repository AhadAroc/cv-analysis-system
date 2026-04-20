import { useState, useEffect, useRef } from 'react';
import './App.css';

const corporateTheme = {
  palette: {
    primary: '#004080',
    text: '#333333',
    subtleText: '#666666',
    border: '#CED4DA',
    backgroundSubtle: '#F8F9FA',
    warningBackground: '#FFF3CD',
    warningText: '#856404',
    badgeBackground: '#E2E8F0',
    badgeText: '#1E293B',
    successBackground: '#D4EDDA',
    successText: '#155724'
  },
  spacing: { xs: '8px', sm: '16px', md: '24px', lg: '32px', xl: '48px' },
  shadow: '0 4px 6px rgba(0,0,0,0.05)',
  radius: '8px',
};

function App() {
  const [file, setFile] = useState(null);
  const [jobDescription, setJobDescription] = useState('');
  const [result, setResult] = useState(null);
  const [loading, setLoading] = useState(false);
  const [fileName, setFileName] = useState('');
  const [rankings, setRankings] = useState([]);
  const [feedbackSent, setFeedbackSent] = useState(false);

  const fileInputRef = useRef(null);

  const fetchRankings = async () => {
    try {
      const response = await fetch('http://localhost:5153/api/cvupload/rankings');
      const data = await response.json();
      setRankings(data);
    } catch (error) {
      console.error("Failed to fetch rankings:", error);
    }
  };

  useEffect(() => {
    fetchRankings();
  }, []);

  const handleMatch = async (e) => {
    e.preventDefault();
    if (!file || !jobDescription) return alert("Please provide both a file and job description.");
    
    setLoading(true);
    setResult(null);
    setFeedbackSent(false);

    const formData = new FormData();
    formData.append('file', file);
    formData.append('jobDescription', jobDescription);

    try {
      const response = await fetch('http://localhost:5153/api/cvupload/match', {
        method: 'POST',
        body: formData,
      });
      const data = await response.json();
      setResult(data);
      fetchRankings(); 
    } catch (error) {
      alert("Analysis failed. Ensure the C# backend is running.");
    } finally {
      setLoading(false);
    }
  };

  const deleteCandidate = async (id) => {
    if (!window.confirm("Are you sure you want to remove this candidate from the system?")) return;
    try {
      await fetch(`http://localhost:5153/api/cvupload/candidate/${id}`, { method: 'DELETE' });
      fetchRankings();
    } catch (error) {
      console.error("Delete operation failed", error);
    }
  };

  const handleFeedback = async (isAccurate) => {
    try {
      await fetch('http://localhost:5153/api/cvupload/feedback', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ fileName, matchScore: result.matchScore, isAccurate }),
      });
      setFeedbackSent(true);
    } catch (error) {
      console.error(error);
    }
  };

  return (
    <div style={{ maxWidth: '800px', margin: '40px auto', fontFamily: 'system-ui, sans-serif', color: corporateTheme.palette.text, padding: '0 20px' }}>
      
      <h1 style={{ fontSize: '28px', fontWeight: 'bold', textAlign: 'center' }}>AI Recruitment Analytics</h1>
      <p style={{ color: corporateTheme.palette.subtleText, textAlign: 'center', marginBottom: '40px' }}>Unified Screening & Bias Detection Engine</p>

      {/* Analysis Form */}
      <form onSubmit={handleMatch} style={{ backgroundColor: 'white', padding: '30px', borderRadius: '8px', border: `1px solid ${corporateTheme.palette.border}`, boxShadow: corporateTheme.shadow, marginBottom: '30px' }}>
        <div style={{ marginBottom: '20px' }}>
          <label style={{ fontWeight: '600', display: 'block', marginBottom: '10px' }}>Candidate Document (PDF or DOCX)</label>
          <div onClick={() => fileInputRef.current.click()} style={{ border: `2px dashed ${corporateTheme.palette.border}`, padding: '30px', textAlign: 'center', cursor: 'pointer', borderRadius: '8px', backgroundColor: corporateTheme.palette.backgroundSubtle }}>
            {fileName ? fileName : "Click to select CV file"}
          </div>
          <input type="file" ref={fileInputRef} accept=".pdf,.docx" onChange={(e) => { setFile(e.target.files[0]); setFileName(e.target.files[0]?.name); }} style={{ display: 'none' }} />
        </div>

        <div style={{ marginBottom: '20px' }}>
          <label style={{ fontWeight: '600', display: 'block', marginBottom: '10px' }}>Job Description</label>
          <textarea rows="4" style={{ width: '100%', padding: '12px', borderRadius: '6px', border: `1px solid ${corporateTheme.palette.border}`, boxSizing: 'border-box' }} value={jobDescription} onChange={(e) => setJobDescription(e.target.value)} />
        </div>

        <button type="submit" disabled={loading} style={{ width: '100%', padding: '14px', backgroundColor: corporateTheme.palette.primary, color: 'white', border: 'none', borderRadius: '6px', cursor: 'pointer', fontWeight: 'bold' }}>
          {loading ? 'Analyzing Profile...' : 'Run Match Analysis'}
        </button>
      </form>

      {/* Detailed Analysis Result */}
      {result && (
        <div style={{ backgroundColor: 'white', padding: '30px', borderRadius: '8px', border: `1px solid ${corporateTheme.palette.border}`, boxShadow: corporateTheme.shadow, marginBottom: '30px' }}>
          <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', marginBottom: '20px' }}>
            <h2 style={{ margin: 0 }}>Candidate Assessment</h2>
            <h1 style={{ margin: 0, color: corporateTheme.palette.primary, fontSize: '48px' }}>{result.matchScore}</h1>
          </div>
          
          <p><strong>Recommendation:</strong> {result.aiRecommendation}</p>

          <div style={{ display: 'flex', flexWrap: 'wrap', gap: '8px', margin: '20px 0' }}>
            {result.extractedSkills?.map(s => <span key={s} style={{ backgroundColor: corporateTheme.palette.badgeBackground, padding: '4px 12px', borderRadius: '20px', fontSize: '12px', fontWeight: '500' }}>{s}</span>)}
          </div>

          {result.biasAnalysis?.containsSensitiveInfo && (
            <div style={{ backgroundColor: corporateTheme.palette.warningBackground, padding: '15px', borderRadius: '6px', color: corporateTheme.palette.warningText, marginTop: '20px' }}>
              <p style={{ fontWeight: 'bold', margin: '0 0 10px 0' }}>Compliance Alert: Bias Detection</p>
              <ul style={{ margin: 0, paddingLeft: '20px', fontSize: '14px' }}>
                {result.biasAnalysis.flaggedCategories.map(c => <li key={c}>{c}</li>)}
              </ul>
            </div>
          )}

          {/* FIXED: Human-in-the-loop Section */}
          <div style={{ marginTop: '30px', paddingTop: '20px', borderTop: `1px dashed ${corporateTheme.palette.border}` }}>
            <p style={{ fontSize: '14px', marginBottom: '15px', fontWeight: '500', color: corporateTheme.palette.text }}>Human-in-the-loop: Verify Score Accuracy</p>
            {feedbackSent ? (
              <span style={{ color: corporateTheme.palette.successText, fontWeight: 'bold', fontSize: '14px' }}>Verification successful. System logs updated.</span>
            ) : (
              <div style={{ display: 'flex', gap: '12px' }}>
                <button 
                  onClick={() => handleFeedback(true)} 
                  style={{ padding: '10px 24px', borderRadius: '4px', border: `1px solid ${corporateTheme.palette.primary}`, cursor: 'pointer', backgroundColor: 'white', color: corporateTheme.palette.primary, fontWeight: '600', fontSize: '14px' }}
                  onMouseOver={(e) => { e.currentTarget.style.backgroundColor = corporateTheme.palette.primary; e.currentTarget.style.color = 'white'; }}
                  onMouseOut={(e) => { e.currentTarget.style.backgroundColor = 'white'; e.currentTarget.style.color = corporateTheme.palette.primary; }}
                >
                  Accurate
                </button>
                <button 
                  onClick={() => handleFeedback(false)} 
                  style={{ padding: '10px 24px', borderRadius: '4px', border: '1px solid #dc3545', cursor: 'pointer', backgroundColor: 'white', color: '#dc3545', fontWeight: '600', fontSize: '14px' }}
                  onMouseOver={(e) => { e.currentTarget.style.backgroundColor = '#dc3545'; e.currentTarget.style.color = 'white'; }}
                  onMouseOut={(e) => { e.currentTarget.style.backgroundColor = 'white'; e.currentTarget.style.color = '#dc3545'; }}
                >
                  Inaccurate
                </button>
              </div>
            )}
          </div>
        </div>
      )}

      {/* Recruitment Insights / Leaderboard */}
      <h2 style={{ fontSize: '20px', marginBottom: '15px' }}>Global Candidate Leaderboard</h2>
      <div style={{ backgroundColor: 'white', borderRadius: '8px', border: `1px solid ${corporateTheme.palette.border}`, overflow: 'hidden', boxShadow: corporateTheme.shadow }}>
        <table style={{ width: '100%', borderCollapse: 'collapse' }}>
          <thead style={{ backgroundColor: corporateTheme.palette.backgroundSubtle }}>
            <tr>
              <th style={{ padding: '15px', textAlign: 'left', fontSize: '14px' }}>Candidate Name</th>
              <th style={{ padding: '15px', textAlign: 'left', fontSize: '14px' }}>Match Score</th>
              <th style={{ padding: '15px', textAlign: 'right', fontSize: '14px' }}>Actions</th>
            </tr>
          </thead>
          <tbody>
            {rankings.map(c => (
              <tr key={c.id} style={{ borderTop: `1px solid ${corporateTheme.palette.border}` }}>
                <td style={{ padding: '15px' }}>{c.name}</td>
                <td style={{ padding: '15px', fontWeight: 'bold', color: corporateTheme.palette.primary }}>{c.matchScore}%</td>
                <td style={{ padding: '15px', textAlign: 'right' }}>
                  <button 
                    onClick={() => deleteCandidate(c.id)}
                    style={{ padding: '4px 12px', borderRadius: '4px', border: '1px solid #dc3545', backgroundColor: 'transparent', color: '#dc3545', cursor: 'pointer', fontSize: '12px' }}
                  >
                    Remove
                  </button>
                </td>
              </tr>
            ))}
            {rankings.length === 0 && (
              <tr><td colSpan="3" style={{ padding: '30px', textAlign: 'center', color: corporateTheme.palette.subtleText }}>No candidate data available in reports.</td></tr>
            )}
          </tbody>
        </table>
      </div>
    </div>
  );
}

export default App;