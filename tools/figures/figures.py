#!/usr/bin/env python3
"""Draws battle figures for a Walpurgis mod from small 3-D models of our own (no game art is read).
A model is a list of coloured balls, posed per frame, seen from eight sides and reduced to the
battle's fixed colours. geo.txt gives only the grid sizes the game asks for."""
import sys, math, os
import numpy as np
from PIL import Image
SS=5; ELEV=math.radians(20); CE,SE=math.cos(ELEV),math.sin(ELEV)
LIGHT=np.array([-0.45,0.75,0.5]); LIGHT/=np.linalg.norm(LIGHT)   # screen right, up, towards the viewer
_S={}
def sphere(n):
    if n not in _S:
        i=np.arange(n)+.5; ph=np.arccos(1-2*i/n); th=math.pi*(1+5**.5)*i
        _S[n]=np.stack([np.cos(th)*np.sin(ph),np.sin(th)*np.sin(ph),np.cos(ph)],1)
    return _S[n]
V=lambda *a:np.array(a,float)

class Model:
    def __init__(s): s.p=[];s.nr=[];s.m=[]
    def ball(s,c,r,mat,rot=None):
        r=np.broadcast_to(np.array(r,float),3); k=np.sort(r); n=int(min(6000,max(150,round(k[1]*k[2]*12.6*SS*SS*.9/50)*50))); U=sphere(n); q=U*r; nn=U/r; nn/=np.linalg.norm(nn,axis=1)[:,None]
        if rot is not None: q=q@rot.T; nn=nn@rot.T
        s.p.append(q+np.asarray(c,float)); s.nr.append(nn); s.m+= [mat]*n
    def limb(s,a,b,r1,r2,mat):
        a,b=map(np.asarray,(a,b)); L=np.linalg.norm(b-a); k=max(2,int(L/(.45*max(min(r1,r2),.5)))+1)
        for t in np.linspace(0,1,k): s.ball(a+(b-a)*t,r1+(r2-r1)*t,mat)
    def turn(s,R,o=(0,0,0)):
        o=np.asarray(o,float); s.p=[(q-o)@R.T+o for q in s.p]; s.nr=[q@R.T for q in s.nr]

def rx(a):c,s_=math.cos(a),math.sin(a);return np.array([[1,0,0],[0,c,-s_],[0,s_,c]])
def ry(a):c,s_=math.cos(a),math.sin(a);return np.array([[c,0,s_],[0,1,0],[-s_,0,c]])   # + pitches forward/down
def rz(a):c,s_=math.cos(a),math.sin(a);return np.array([[c,-s_,0],[s_,c,0],[0,0,1]])

def render(model,facing,w,h,footx,foot_y,ramps,shadow=True,lift=0):
    a=facing*math.pi/4; P=np.concatenate(model.p); N=np.concatenate(model.nr)
    def proj(Q):
        R=Q[:,0]*math.sin(a)-Q[:,1]*math.cos(a); D=Q[:,0]*math.cos(a)+Q[:,1]*math.sin(a)
        return R, Q[:,2]*CE+D*SE, Q[:,2]*SE-D*CE
    mats=sorted(ramps); mi=np.array([mats.index(m) for m in model.m])
    X,Y,Z=proj(P); nx,ny,nz=proj(N); ok=nz>-.05
    sh=np.clip(nx*LIGHT[0]+ny*LIGHT[1]+nz*LIGHT[2],0,1)*.8+.2*np.clip(nz,0,1)
    flat=np.array([q in FLAT for q in mats])[mi]; ok&=~flat|(nz>.35)          # painted marks are seen from in front only
    px=np.floor((X+footx+.5)*SS).astype(int); py=np.floor((foot_y-Y)*SS).astype(int)
    ok&=(px>=0)&(px<w*SS)&(py>=0)&(py<h*SS)
    o=np.flatnonzero(ok); o=o[np.argsort(Z[o])]
    buf=np.full((h*SS,w*SS),-1); buf[py[o],px[o]]=o
    out=np.zeros((h,w),np.uint8)
    if shadow:
        S=P.copy(); S[:,2]=0; r,y,_=proj(S); sx=np.floor(r+footx+.5).astype(int); sy=np.floor(foot_y-y*.55).astype(int)
        g=(sx>=0)&(sx<w)&(sy>=0)&(sy<h); cnt=np.zeros((h,w),int); np.add.at(cnt,(sy[g],sx[g]),1); 
        for y in range(h):
            xs=np.flatnonzero(cnt[y]>2)
            if len(xs)>1: out[y,xs[0]:xs[-1]+1]=5
    for y in range(h):
        for x in range(w):
            c=buf[y*SS:(y+1)*SS,x*SS:(x+1)*SS].ravel(); c=c[c>=0]
            if len(c)<SS*SS*.42: continue
            k=mi[c]; wt=np.bincount(k,minlength=len(mats)).astype(float)
            for q,m in enumerate(mats): wt[q]*=BOOST.get(m,1)
            m=int(wt.argmax()); ramp=ramps[mats[m]]; s=sh[c[k==m]].mean()
            out[y,x]=ramp[min(len(ramp)-1,int((1-s)*len(ramp)))]
    return out
FLAT={'cross','crossr','stripe'}
BOOST={'face':1.8,'eye':4,'horn':1.5,'sash':1.25,'blade':1.5,'trim':1.5,'claw':2,'beak':2}

# ---------------------------------------------------------------- a man on foot
MAN=dict(linen=[13,123,124,125,126],sash=[147,148],hose=[133,134,135,136],wrap=[245,128,126,138],boot=[136,137],
 fur=[131,132,133,134,136],face=[141,122,142],hair=[21,20,19,245],club=[144,145,134],blade=[15,13,7,8],trim=[147,148],shade=[125,126,8])
def man(legs=(0,0),arm=(0,0),off=(0.15,0.25),weapon='CL',lean=0,twist=0,knee=(0,0),crouch=0):
    """legs: swing of left and right leg; arm: (raise, outwards) of the weapon arm, 0 hanging, pi up; off: the other arm."""
    m=Model(); hip=11.2-crouch
    for s,(sw,kn) in zip((1,-1),zip(legs,knee)):
        H=V(0,s*1.9,hip); K=H+V(math.sin(sw),0,-math.cos(sw))*5.4+V(0,s*.3,0); f=sw-kn
        A=K+V(math.sin(f),0,-math.cos(f))*5.0; A[2]=max(A[2],.9)
        m.limb(H,K,1.75,1.35,'hose'); m.limb(K,A,1.3,1.05,'wrap'); m.limb(A,A+V(1.7,0,-.2),1.0,.8,'boot')
    b=Model()
    b.ball((0,0,hip+6.3),(2.3,3.5,4.0),'linen'); b.ball((0,0,hip+1.6),(2.5,3.3,2.0),'linen')
    for k in range(12):                                   # the skirt of the tunic and its border
        t=k*math.pi/6; d=V(math.cos(t)*1.5,math.sin(t)*2.1,0)
        b.limb(d+V(0,0,hip+1),d*1.6+V(0,0,hip-3.2),1.5,1.5,'linen'); b.ball(d*1.55+V(0,0,hip-3.9),(1.1,1.1,.75),'trim')
    for k in range(16):
        t=k*math.pi/8; b.ball((math.cos(t)*2.2,math.sin(t)*3.1,hip+3.0),(.8,.8,.55),'sash')
    for k in range(14):                                   # fur mantle over the shoulders
        t=k*math.pi/7; b.ball((math.cos(t)*1.5-.2,math.sin(t)*3.0,hip+9.1),(1.45,1.5,1.25),'fur')
    b.ball((-1.2,0,hip+7.2),(1.8,3.0,2.7),'fur')
    hd=V(.5,0,hip+12.6); b.ball(hd,(1.75,1.65,2.1),'face'); b.ball(hd+V(-.7,0,-.2),(1.6,1.9,2.1),'hair'); b.ball(hd+V(.9,0,-1.5),(1.1,1.35,1.1),'hair')
    b.ball(hd+V(-.1,0,1.7),(2.1,2.1,1.25),'fur'); b.ball(hd+V(-.1,0,2.6),(1.5,1.5,1.0),'fur')
    def armat(s,up,out,wpn):
        S=V(0,s*3.7,hip+8.6); d=V(math.sin(up)*math.cos(out),s*math.sin(out)+.0,-math.cos(up)*math.cos(out)); E=S+d*3.7
        u2=up+.5; d2=V(math.sin(u2)*math.cos(out*.5),s*math.sin(out*.5),-math.cos(u2)*math.cos(out*.5)); Hn=E+d2*3.4
        b.limb(S,E,1.45,1.2,'linen'); b.limb(E,Hn,1.05,.95,'linen'); b.ball(Hn,1.05,'face')
        if wpn:
            u3=u2+1.0; w=V(math.sin(u3)*math.cos(out*.5),s*math.sin(out*.5),-math.cos(u3)*math.cos(out*.5))
            if weapon=='CL': b.limb(Hn-w*1.2,Hn+w*6.2,.7,1.35,'club')
            else: b.limb(Hn-w*1.0,Hn+w*8.6,.55,.5,'blade'); b.limb(Hn+w*.9+V(0,1.3,0),Hn+w*.9-V(0,1.3,0),.5,.5,'hose')
    armat(-1,arm[0],arm[1],True); armat(1,off[0],off[1],False)
    b.turn(rz(twist)@ry(lean),(0,0,hip)); m.p+=b.p; m.nr+=b.nr; m.m+=b.m
    return m
def man_walk(f,w):
    if f==0: return man(weapon=w)
    t=(f-1)/8*2*math.pi; s=math.sin(t); c=math.cos(t)
    return man(legs=(.55*s,-.55*s),knee=(.15+.55*max(0,c),.15+.55*max(0,-c)),arm=(.15+.3*s,.12),off=(-.3*s,.15),weapon=w,lean=.05)
STR=dict(legs=(.5,-.45),knee=(.35,.1),crouch=.8)
def man_fight(f,w):
    return [lambda:man(legs=(.15,-.15),arm=(.5,.15),off=(.6,.2),weapon=w),
     lambda:man(legs=(.3,-.25),knee=(.2,.1),arm=(1.1,.3),off=(.8,.2),weapon=w),
     lambda:man(arm=(2.75,.2),off=(.9,.3),weapon=w,lean=-.12,twist=-.25,**STR),
     lambda:man(arm=(2.1,.1),off=(.5,.4),weapon=w,lean=.06,**STR),
     lambda:man(arm=(1.2,.0),off=(.1,.5),weapon=w,lean=.2,twist=.15,**STR),
     lambda:man(arm=(.45,-.25),off=(-.2,.5),weapon=w,lean=.25,twist=.35,**STR),
     lambda:man(arm=(.9,.35),off=(.7,.3),weapon=w,lean=.05,**STR)][f]()
def man_die(f,w):
    if f==0: return man(legs=(.3,-.2),knee=(.7,.5),crouch=1.5,arm=(1.5,1.1),off=(1.4,1.1),weapon='no',lean=-.25)
    m=man(legs=(.1,-.2),arm=(1.9,.6),off=(.4,.7),weapon='no'); m.turn(ry(math.pi/2),(0,0,0))
    for q in m.p: q[:,0]-=11; q[:,2]+=3
    return m

# ---------------------------------------------------------------- a wisent
WIS=dict(coat=[132,132,133,134,135,136],mane=[134,135,136,137,248],horn=[125,138,8],eye=[15],hoof=[137,248],muz=[125,126,136])
def wisent(ph=None,head=0,drop=0,lunge=0,rear=0,die=0):
    m=Model(); hb=8.2-die*4.6
    def leg(x,y,sw,top,mat):
        if die: m.limb((x,y,hb-1),(x+(4 if x>0 else -3),y*2.4,1),1.7,.9,mat); return
        K=V(x+math.sin(sw)*3.4,y,top-math.cos(sw)*3.6); f=sw-.25-.5*max(0,math.cos(ph+ (0 if sw>0 else 3)) if ph is not None else 0)
        A=V(K[0]+math.sin(f)*3.6,y,.9); m.limb((x,y,top),K,1.9,1.15,mat); m.limb(K,A,1.05,.85,mat); m.ball(A+V(.2,0,-.1),(1.15,1,.8),'hoof')
    s=[.5*math.sin(ph+o) if ph is not None else q for o,q in zip((0,math.pi,math.pi*.9,math.pi*1.9),(.15,-.12,-.15,.12))]
    leg(6,2.7,s[0],hb,'mane'); leg(6,-2.7,s[1],hb,'mane'); leg(-7.5,2.8,s[2],hb,'coat'); leg(-7.5,-2.8,s[3],hb,'coat')
    b=Model(); b.ball((-7,0,hb+1.6),(4.6,4.2,3.9),'coat'); b.ball((-1,0,hb+2.0),(6.5,4.6,4.3),'coat'); b.ball((4.6,0,hb+3.2),(5.0,4.7,5.3),'mane')
    b.ball((3.9,0,hb+6.9),(3.7,2.6,2.6),'mane'); b.ball((7.2,0,hb+1.5),(3.4,3.9,4.6),'mane')
    b.limb((-11.3,0,hb+2.5),(-12.3,0,hb-3.2),.6,.45,'mane'); b.ball((-12.3,0,hb-3.8),(.9,.8,1.5),'mane')
    h=Model(); c=V(11.2+lunge,0,hb+2.2-drop)
    h.limb(V(7.5,0,hb+3),c,3.0,2.3,'mane'); h.ball(c,(2.4,2.1,2.7),'mane'); h.limb(c+V(.8,0,-1),c+V(2.6,0,-2.9),1.7,1.15,'mane'); h.ball(c+V(3.0,0,-3.2),(.9,1.1,.9),'muz')
    h.ball(c+V(.4,0,-3.9),(1.1,.9,1.8),'mane')
    for y in(1,-1):
        h.limb(c+V(.3,y*1.9,1.6),c+V(.5,y*3.5,2.3),.75,.65,'horn'); h.limb(c+V(.5,y*3.5,2.3),c+V(.7,y*3.3,4.3),.65,.45,'horn')
    h.turn(ry(head),(8,0,hb+3)); b.p+=h.p;b.nr+=h.nr;b.m+=h.m
    if rear: b.turn(ry(-rear),(-7,0,hb))
    if die: b.turn(rx(.5*die),(0,0,hb))
    m.p+=b.p;m.nr+=b.nr;m.m+=b.m; return m
def wis_walk(f): return wisent(ph=f/6*2*math.pi,head=.05*math.sin(f/6*4*math.pi),drop=.4)
def wis_fight(f): return [lambda:wisent(head=.15),lambda:wisent(head=.5,drop=1.2,lunge=-1),lambda:wisent(head=.65,drop=2,lunge=.3),lambda:wisent(head=.2,drop=.6,lunge=1.5),lambda:wisent(head=-.35,lunge=1.2,rear=.06),lambda:wisent(head=-.1)][f]()
def wis_die(f): return wisent(head=.6,drop=2,rear=-.12) if f==0 else wisent(head=.55,drop=-.5,die=1)

# ---------------------------------------------------------------- an aitvaras: a black cock in the air with a tail of fire
AIT=dict(body=[126,250,247,248],wing=[8,250,247,248],comb=[253,160,146],beak=[252,249],eye=[252],fire=[252,21,249,18,16],ember=[249,253,160],claw=[21,19])
def aitvaras(flap=0,t=0,pitch=0,claws=0,z=15,die=0):
    m=Model(); m.ball((0,0,z),(4.3,2.7,3.0),'body'); m.limb((2.8,0,z+1.2),(5.6,0,z+5.8),2.1,1.25,'body')
    hd=V(6.1,0,z+6.9); m.ball(hd,(1.7,1.4,1.5),'body'); m.limb(hd+V(1.3,0,-.1),hd+V(3.3,0,-.7),.8,.35,'beak')
    for k,zz in enumerate((1.7,2.2,1.6)): m.ball(hd+V(.9-k*1.1,0,zz),(.75,.5,1.0),'comb')
    m.ball(hd+V(1.0,0,-1.8),(.55,.5,.9),'comb')
    for y in(1,-1):
        m.ball(hd+V(.9,y*1.2,.35),.42,'eye')
        for k in range(7):                                # wing feathers, fanned from the shoulder
            s=k/6; root=V(1.6-2.6*s,y*2,z+1.6); L=10.5-3.2*s; d=V(.15-.75*s,y*math.cos(flap),math.sin(flap)); d/=np.linalg.norm(d)
            m.limb(root,root+d*L,1.15,.7,'wing')
        m.limb((.5+claws,y*1.2,z-2.4),(1.6+claws*3,y*1.4,z-5.2+claws),.65,.5,'claw'); m.ball((2.3+claws*3,y*1.4,z-5.4+claws),(1.1,.6,.45),'claw')
    for k in range(26):                                   # the tail burns and waves
        s=k/25; x=-3-11.5*s; wv=math.sin(s*6-t)*2.4*s
        m.ball((x,wv,z+1+2.5*math.sin(s*3.0)-3.5*s*s),(1.1,2.1*(1-.55*s),2.1*(1-.6*s)+.3),'fire' if s<.72 else 'ember')
    if pitch: m.turn(ry(pitch),(0,0,z))
    return m
def ait_walk(f): a=f/5*2*math.pi; return aitvaras(.15+.75*math.sin(a),a,.08,z=15+.8*math.cos(a))
def ait_fight(f): return [lambda:aitvaras(.5,0,-.1),lambda:aitvaras(1.0,1,-.3,z=16),lambda:aitvaras(1.1,2,-.45,.6,z=16),lambda:aitvaras(.3,3,.05,1.2),lambda:aitvaras(-.4,4,.3,1.0,z=14),lambda:aitvaras(-.2,5,.1,.4),lambda:aitvaras(.5,6,0)][f]()
def ait_die(f): return aitvaras(.7,1,.5,z=10) if f==0 else aitvaras(-.02,2,.12,z=3.2)

JOBS={'samogitian':('E03',MAN,{'WKCL':lambda f:man_walk(f,'CL'),'WKSW':lambda f:man_walk(f,'SW'),'CBCL':lambda f:man_fight(f,'CL'),'CBSW':lambda f:man_fight(f,'SW'),'DY':lambda f:man_die(f,'CL')}),
 'wisent':('M21',WIS,{'WKBE':wis_walk,'CBBE':wis_fight,'DY':wis_die}),
 'aitvaras':('M05',AIT,{'WKGG':ait_walk,'CBGG':ait_fight,'DY':ait_die})}
def palette():
    """The battle's fixed colours that the ramps use (r, g, b), for viewing; the game draws by index."""
    return PAL
if __name__=='__main__':
    geo={}
    for l in open(sys.argv[1]):
        p=l.split(); g=dict(x.split('=') for x in p[2:]); geo[p[1]]=g
    outdir=sys.argv[2]; pal=[0]*768
    for l in open(sys.argv[3]):
        k,r,g,b=map(int,l.split()); pal[3*k:3*k+3]=[r,g,b]
    for name,(code,ramps,anims) in JOBS.items():
        if len(sys.argv)>4 and name not in sys.argv[4:]: continue
        os.makedirs(f'{outdir}/{name}',exist_ok=True)
        for a,fn in anims.items():
            g=geo[code+a]; N=int(g['n']); cw,ch=map(int,g['cell'].split('x')); H=int(g['H']); foot=list(map(int,g['foot'].split(','))); wd=list(map(int,g['widths'].split(',')))
            sheet=np.zeros((ch*8,cw*N),np.uint8); cut=0
            for f in range(N):
                m=fn(f)
                for d in range(8):
                    big=render(m,d,wd[d]+16,ch,foot[d]+8,H-int(g['baseY']),ramps)
                    cut=max(cut,int((big[:,:8]>0).sum()-(big[:,:8]==5).sum()+(big[:,wd[d]+8:]>0).sum()-(big[:,wd[d]+8:]==5).sum()))
                    sheet[d*ch:(d+1)*ch,f*cw:f*cw+wd[d]]=big[:,8:8+wd[d]]
            im=Image.fromarray(sheet,'P'); im.putpalette(pal); im.info['transparency']=0; im.save(f'{outdir}/{name}/{a}.png',transparency=0); print(name,a,sheet.shape,'largest cut',cut)
