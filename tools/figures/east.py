#!/usr/bin/env python3
"""The eastern set: people and creatures, drawn from our own ball models (see figures.py). No game art is read.
usage: python3 tools/figures/east.py geo.txt <output folder> colours.txt [names]   (README.md beside this says more)"""
import sys,os,math
from multiprocessing import Pool
import numpy as np
from PIL import Image
from figures import *
import figures as F
F.BOOST.update(cross=1.5,crossr=1.5,eye=4,belt=1.3,plume=1.6,metal2=1.0,dark=1.15,string=2.2,point=2,gold=2,stripe=2,shieldrim=1.2)
RAMP=dict(skin=[120,122,142],hair=[20,19,245],hairb=[134,135,136],hairg=[123,124,126],hairr=[17,16,129],
 white=[15,15,13,124],linen=[13,123,124,126],grey=[123,124,125,126],dgrey=[126,8,247],black=[8,247,247,248],brown=[130,131,132,133],dbrown=[133,134,135,136],tan=[21,20,19,130],
 blue=[29,28,147,148],red=[253,160,161,162],wine=[161,139,163,137],yellow=[252,21,246,19],plum=[251,251,138,247],teal=[3,3,148,250],
 mail=[124,126,8,247],steel=[15,13,124,126,8],dsteel=[124,126,8,247],fur=[131,132,133,135],gfur=[125,126,8,247],tblue=[28,147,147,148],quilt=[245,130,131,132],soot=[126,8,247],cross=[248],crossr=[160],belt=[136],blade=[15,13,7],wood=[144,145,134],point=[15,13],string=[138],
 plume=[253,160],dark=[247,248],eye=[252],gold=[252,20],skinp=[124,125],wolf=[124,126,8,247],wolfb=[133,134,135,247],claw=[15,13],leaf=[246,19],horn=[21,20,19])
RAMP['shieldrim']=[136]
# ------------------------------------------------------------------ people, to the scale of the game's own men:
# 28 dots tall, a head 3 dots wide, shoulders 7 to 9 with the arms, and long legs
def man(o,legs=(0,0),arm=(0,0),off=(0.1,0.12),weapon='SW',lean=0,twist=0,knee=(0,0),crouch=0,two=None):
    g=o.get; m=Model(); hip=13.6-crouch; robe=g('robe')
    if robe: legs=(legs[0]*.45,legs[1]*.45); knee=(knee[0]*.3,knee[1]*.3)
    for s,(sw,kn) in zip((1,-1),zip(legs,knee)):
        H=V(0,s*1.25,hip); K=H+V(math.sin(sw),0,-math.cos(sw))*6.4+V(0,s*.25,0); f=sw-kn
        A=K+V(math.sin(f),0,-math.cos(f))*6.3; A[2]=max(A[2],.7)
        m.limb(H,K,1.45,1.15,g('hose','dbrown')); m.limb(K,A,1.1,.9,g('shin',g('hose','dbrown'))); m.limb(A,A+V(1.5,0,-.2),.9,.7,g('boot','dark'))
        if g('talons'): [m.limb(A,A+V(2.6,s*q,-.3),.5,.35,'claw2') for q in(-1.1,0,1.1)]; m.limb(A,A+V(-1.4,0,-.3),.45,.35,'claw2')
    b=Model(); c=g('coat','linen'); c2=g('coat2',c); hem=hip-g('hem',3.2); wd=g('bulk',1.0)
    b.ball((0,0,hip+6.0),(1.75*wd,2.55*wd,3.1),c); b.ball((0,0,hip+2.2),(1.6*wd,2.1*wd,2.3),c)
    for k in range(12):
        t=k*math.pi/6; d=V(math.cos(t)*.9*wd,math.sin(t)*1.3*wd,0); fl=g('flare',1.45)
        mat=c2 if (g('halves') and math.sin(t)>0) else c
        b.limb(d+V(0,0,hip+1.2),d*fl+V(0,0,hem),1.0,1.0,mat)
        if g('trim'): b.ball(d*fl+V(0,0,hem-.5),(1.0,1.0,.55),g('trim'))
    if g('halves'): b.ball((0,1.3*wd,hip+5),(1.8*wd,1.45*wd,4.3),c2)
    if g('belt','belt'):
        for k in range(14):
            t=k*math.pi/7; b.ball((math.cos(t)*1.45*wd,math.sin(t)*2.05*wd,hip+2.3),(.65,.65,.5),g('belt','belt'))
    sm=g('shoulder')
    if sm:
        for k in range(12):
            t=k*math.pi/6; b.ball((math.cos(t)*1.0-.1,math.sin(t)*2.1,hip+8.6),(1.1,1.15,1.0),sm)
        if g('fringe'): b.ball((0,0,hip+7.3),(1.95,2.7,1.5),sm)
    if g('cloak'):
        for y in np.linspace(-2.1,2.1,7): b.limb((-1.5,y,hip+8.2),(-2.5,y*1.25,hip-g('cloaklen',7.5)),.85,.8,g('cloak'))
    cr=g('cross')                                          # a cross on breast and back, latin or T-shaped
    if cr:
        mat,kind=cr
        for x in((1.75*wd,-1.75*wd) if not g('cloak') else (1.75*wd,-3.0)):
            top=hip+7.3
            sg=np.sign(x)
            for z in np.linspace(top+(0 if kind=='tau' else .7),top-4.0,16): b.ball((x+sg*.45,0,z),(.12,.5,.5),mat)
            for y in np.linspace(-1.15,1.15,9): b.ball((x+sg*.35,y,top-(0 if kind=='tau' else .8)),(.12,.5,.5),mat)
    if g('stripe'): b.limb((1.9*wd,-1.6,hip+8),(1.9*wd,1.5,hip+2.5),.5,.5,g('stripe'))
    # the head
    hd=V(.35,0,hip+11.9); hg=g('head','bare'); hr=g('hair','hair')
    b.ball(hd+V(-.3,0,-1.9),(.9,.95,1.0),g('neck','skin')); b.ball(hd,(1.35,1.25,1.65),'skin')
    if hg!='hood' and hr: b.ball(hd+V(-.6,0,.1),(1.2,1.45,1.6),hr)
    if g('beard'): b.ball(hd+V(.85,0,-1.5),(.8,1.0,g('beardlen',.9)),hr)
    hm=g('hat','steel')
    if hg=='bare': b.ball(hd+V(-.15,0,1.0),(1.35,1.4,.9),hr)
    if hg=='long': b.ball(hd+V(-.15,0,1.0),(1.4,1.5,.95),hr); b.limb(hd+V(-1,0,0),hd+V(-1.5,0,-5),1.45,1.1,hr)
    if hg=='furcap': b.ball(hd+V(0,0,1.05),(1.6,1.6,.75),hm); b.ball(hd+V(-.1,0,1.8),(1.15,1.15,.8),g('hat2',hm))
    if hg=='hood': b.ball(hd+V(-.5,0,.3),(1.45,1.6,1.9),hm); b.ball(hd+V(.1,0,1.4),(1.35,1.4,.75),hm); b.ball(hd+V(-1.4,0,1.2),(.8,.8,.8),hm); b.ball(hd+V(-.2,0,-2.3),(1.7,2.2,1.0),hm)
    if hg=='mask': b.ball(hd+V(-.4,0,.3),(1.5,1.6,1.95),hm); b.ball(hd+V(.5,0,-1.2),(1.3,1.4,1.0),hm); b.ball(hd+V(-.2,0,-2.3),(1.7,2.2,1.0),hm)
    if hg=='kettle':
        b.ball(hd+V(0,0,1.3),(1.35,1.35,1.1),hm)
        for k in range(14): t=k*math.pi/7; b.ball(hd+V(math.cos(t)*1.7,math.sin(t)*1.75,.9),(.7,.7,.4),hm)
    if hg in('bascinet','spired'):                        # a pointed helmet with a curtain of mail
        b.ball(hd+V(-.25,0,.7),(1.55,1.6,1.5),hm); b.limb(hd+V(-.2,0,1.6),hd+V(-.3,0,3.4 if hg=='spired' else 2.6),.95,.3,hm); b.ball(hd+V(-.3,0,-1.9),(1.6,2.0,1.4),g('mailmat','mail')); b.ball(hd+V(-.7,0,-.5),(1.2,1.6,1.3),g('mailmat','mail'))
        if g('visor'): b.ball(hd+V(.7,0,-.2),(1.25,1.25,1.3),hm); b.limb(hd+V(1.9,-.8,.5),hd+V(1.9,.8,.5),.35,.35,'dark')
    if hg=='great': b.ball(hd+V(-.3,0,-1.7),(1.6,1.9,1.4),'mail'); b.ball(hd+V(-.5,0,-.2),(1.6,1.7,1.9),hm); b.ball(hd+V(0,0,.2),(1.7,1.65,2.2),hm); b.ball(hd+V(0,0,1.4),(1.6,1.6,.8),hm); b.limb(hd+V(1.5,-1.0,.5),hd+V(1.5,1.0,.5),.3,.3,'dark')
    if hg=='tatar': b.ball(hd+V(0,0,1.0),(1.65,1.65,.7),g('hat2','fur')); b.limb(hd+V(0,0,1.3),hd+V(-.2,0,2.7),1.15,.4,hm); b.limb(hd+V(-1.2,0,0),hd+V(-1.5,0,-2.6),.6,.45,hr)
    if hg=='chaperon': b.ball(hd+V(0,0,1.2),(1.7,1.75,.95),hm); b.limb(hd+V(-.6,1.2,1),hd+V(-1,2.1,-2.5),.7,.55,hm)
    if hg=='wreath': b.ball(hd+V(-.15,0,1.1),(1.35,1.4,.9),hr); [b.ball(hd+V(1.45*math.cos(t),1.45*math.sin(t),.95),(.45,.45,.4),'leaf') for t in np.linspace(0,6.28,12)]
    if hg=='scarf': b.ball(hd+V(-.2,0,.9),(1.5,1.5,1.15),hm); b.limb(hd+V(-1.4,0,.5),hd+V(-2,.4,-1.4),.6,.4,hm)
    if g('plume'): 
        if g('plume')=='horns': [b.limb(hd+V(0,y*.9,2),hd+V(-.2,y*2.4,4.4),.5,.35,'gold') for y in(1,-1)]
        else: b.limb(hd+V(-.3,0,2.4),hd+V(-.9,0,5.0),.5,.7,g('plume')); b.limb(hd+V(-.9,0,5.0),hd+V(-2.4,0,4.4),.7,.5,g('plume'))
    sl=g('sleeve',c); fa=g('fore',sl); gl=g('hand','skin')
    if g('pauldron'): [b.ball((0,s*2.9,hip+8.1),(1.25,1.15,1.1),g('pauldron')) for s in(1,-1)]
    def armat(s,up,out,wpn):
        S=V(0,s*2.75,hip+8.0); d=V(math.sin(up)*math.cos(out),s*math.sin(out),-math.cos(up)*math.cos(out)); E=S+d*3.9
        u2=up+(.35 if not two else .7); oo=out*.5; d2=V(math.sin(u2)*math.cos(oo),s*math.sin(oo),-math.cos(u2)*math.cos(oo)); Hn=E+d2*3.7
        b.limb(S,E,1.1,.9,sl); b.limb(E,Hn,.85,.75,fa); b.ball(Hn,.85,gl)
        if g('shield') and s>0 and weapon!='BW':
            sh,shm,shc=g('shield'); C=Hn+V(.9,.9,.4)
            for z in np.linspace(-1,1,11):
                w={'heater':1.75*(1 if z>-.1 else max(.15,1+z*1.0)),'round':1.9*math.sqrt(max(.05,1-z*z)),'pavise':1.5,'almond':1.5*max(.12,(1-max(0,-z))*(1 if z<.5 else .85))}[sh]
                ln={'heater':2.6,'round':1.9,'pavise':3.6,'almond':3.5}[sh]
                for y in np.linspace(-w,w,7): b.ball(C+V(.35*(1-abs(y)/2),y,z*ln),(.4,.5,.55),shm)
            if sh=='pavise': b.limb(C+V(.9,0,-3.6),C+V(.9,0,3.6),.5,.5,shc)
            elif shc: b.limb(C+V(.7,0,-1.8),C+V(.7,0,1.8),.45,.45,shc); b.limb(C+V(.7,-1.2,.5),C+V(.7,1.2,.5),.45,.45,shc)
        if wpn:
            u3=u2+.95; w=V(math.sin(u3)*math.cos(oo),s*math.sin(oo),-math.cos(u3)*math.cos(oo)); q=V(0,1.1,0)
            if weapon=='CL': b.limb(Hn-w*1.0,Hn+w*5.6,.5,1.05,'wood')
            elif weapon in('SW','SA'):
                if weapon=='SA': [b.ball(Hn+w*t+V(0,0,1)*(.02*t*t),(.45,.45,.45),'blade') for t in np.linspace(-.8,8,26)]
                else: b.limb(Hn-w*.9,Hn+w*8.6,.45,.42,'blade')
                b.limb(Hn+w*.9+q,Hn+w*.9-q,.4,.4,'dark')
            elif weapon=='FL':                             # a flail: a staff, a short chain and the swingle
                T=Hn+w*6; d3=V(w[0]*.5,w[1],w[2]*.5-.75); d3=d3/np.linalg.norm(d3); b.limb(Hn-w*2,T,.42,.42,'wood'); b.limb(T,T+d3*1.0,.35,.35,'dark'); b.limb(T+d3*1.2,T+d3*4.0,.65,.75,'wood')
            elif weapon in('AX','MC','A2','HM'):
                L=6.5 if weapon!='A2' else 9; b.limb(Hn-w*(1.2 if weapon!='A2' else 3),Hn+w*L,.42,.42,'wood'); T=Hn+w*(L-.6)
                if weapon=='MC': b.ball(T+w*.4,1.05,'blade')
                elif weapon=='HM': p=np.cross(w,V(0,1,0)); b.limb(T-p*1.5,T+p*1.5,.75,.75,'blade')
                else: p=np.cross(w,V(0,1,0)); [b.ball(T-p*t+w*(.0+u*t*.35),(.5,.4,.5),'blade') for t in(.5,1.2,1.8) for u in(-1,0,1)]
            elif weapon=='S2': b.limb(Hn-w*2.4,Hn+w*11,.45,.42,'blade'); b.limb(Hn+w*.9+q*1.4,Hn+w*.9-q*1.4,.42,.42,'dark')
    if two:                                                # both hands on a staff or spear: two=(height, tilt, forward push, half length, side swing)
        z,ti,px,L,yaw=two; C=V(2.9+px,-.4,hip+z); w=V(math.cos(ti)*math.cos(yaw),math.cos(ti)*math.sin(yaw),math.sin(ti))
        for s,t in((-1,-1.9),(1,2.4)):
            S=V(0,s*2.75,hip+8.0); Hn=C+w*t*.9; E=(S+Hn)/2+V(-.5,s*.9,-1.3); b.limb(S,E,1.1,.9,sl); b.limb(E,Hn,.85,.75,fa); b.ball(Hn,.85,gl)
        b.limb(C-w*L,C+w*L,.42,.42,'wood')
        if weapon=='SP': b.limb(C+w*L,C+w*(L+2.2),.7,.35,'point')
        if weapon=='HB': p=np.cross(w,V(0,1,0)); b.limb(C+w*L,C+w*(L+2.4),.5,.35,'point'); [b.ball(C+w*(L-1+u)-p*t,(.55,.5,.55),'point') for t in(.6,1.4,2) for u in(-.7,0,.7)]
    elif weapon=='BW':                                     # bow in the left hand, the right draws
        dr=arm[0]; Hl=V(2.2+2.6*min(1,dr),1.9,hip+4.5+3.2*min(1,dr)); S=V(0,2.75,hip+8); b.limb(S,(S+Hl)/2+V(0,.5,-.4),1.1,.9,sl); b.limb((S+Hl)/2+V(0,.5,-.4),Hl,.85,.75,fa); b.ball(Hl,.85,gl)
        S=V(0,-2.75,hip+8); Hr=V(1.0 if dr>.9 else 1.8,-1.0,hip+(8 if dr>.5 else 4)); E=(S+Hr)/2+V(-.6,-1.6,-.6); b.limb(S,E,1.1,.9,sl); b.limb(E,Hr,.85,.75,fa); b.ball(Hr,.85,gl)
        for t in np.linspace(-1,1,21): b.ball(Hl+V(.9-1.9*t*t+(.9 if abs(t)>.85 else 0),0,t*4.3),(.42,.42,.45),'wood')
        if dr>.9: b.limb(Hr,Hl+V(2,0,.2),.3,.3,'point')
    else:
        armat(-1,arm[0],arm[1],True); armat(1,off[0],off[1],False)
    if g('quiver'): b.limb((-1.3,-1.8,hip+1),(-1.9,-2.2,hip-2.5),.9,.7,'wood')
    b.turn(rz(twist)@ry(lean),(0,0,hip)); m.p+=b.p; m.nr+=b.nr; m.m+=b.m
    return m
STAFF={'SP':(4.2,.12,0,7.5,0),'QS':(3.2,.15,0,7,.9),'PT':(3.2,.15,0,7,.9),'HB':(4,.3,0,7,0)}
def walk(o,f,w,n=9):
    two=STAFF.get(w)
    if f==0: return man(o,weapon=w,two=two)
    t=(f-1)/8*2*math.pi; s,c=math.sin(t),math.cos(t)
    return man(o,legs=(.37*s,-.37*s),knee=(.1+.5*max(0,c),.1+.5*max(0,-c)),arm=(.08+.16*s,.05),off=(-.25*s+.05,.1),weapon=w,lean=.03,two=two)
ST=dict(legs=(.45,-.4),knee=(.3,.1),crouch=.7)
def fight(o,f,w,n=7):
    if w in STAFF:
        z,ti,px,L,yw=STAFF[w]
        P=([(5,.1,0),(5,.1,-1),(5.5,.05,-2),(6,0,1),(6,0,3),(6,0,3.4),(5,.1,1)] if w=='SP' else [(5,.4,0),(6,.8,0),(8,1.1,0),(7,.5,1.5),(5,-.1,2.2),(4,-.3,2),(5,.2,.5)])[f]
        return man(o,weapon=w,two=(P[0],P[1],P[2],L,0 if w=='SP' else yw*.4),lean=.02*P[2],**ST)
    if w=='BW': return man(o,weapon=w,arm=([.2,.6,.95,1,1,.7,.3][f],0),**ST)
    k=dict(weapon=w)
    if w=='S2' and n==8 and f==7: f=6
    return [lambda:man(o,legs=(.12,-.12),arm=(.4,.1),off=(.4,.15),**k),
     lambda:man(o,legs=(.25,-.2),knee=(.2,.1),arm=(1.0,.2),off=(.6,.2),**k),
     lambda:man(o,arm=(2.7,.15),off=(.7,.3),lean=-.1,twist=-.2,**ST,**k),
     lambda:man(o,arm=(2.1,.1),off=(.4,.3),lean=.05,**ST,**k),
     lambda:man(o,arm=(1.2,.0),off=(.1,.4),lean=.15,twist=.15,**ST,**k),
     lambda:man(o,arm=(.45,-.15),off=(-.2,.4),lean=.18,twist=.3,**ST,**k),
     lambda:man(o,arm=(.8,.25),off=(.5,.25),lean=.04,**ST,**k)][f]()
def die(o,f):
    if f==0: return man(o,legs=(.3,-.2),knee=(.7,.5),crouch=1.6,arm=(1.5,.9),off=(1.4,.9),weapon='no',lean=-.25)
    m=man(dict(o,robe=0),legs=(.95,.6),knee=(1.7,1.5),arm=(1.9,.4),off=(.4,.5),weapon='no'); m.turn(ry(math.pi/2),(0,0,0))
    for q in m.p: q[:,0]-=15.5; q[:,2]+=2.4
    return m
def O(**k): return k
# what the Order's men wear
PEOPLE={
 'samogitian':('E03','CL SW',O(coat='linen',trim='blue',belt='blue',shoulder='fur',hose='brown',shin='linen',boot='dbrown',head='furcap',hat='fur',hair='hair',beard=1)),
 'order-servant':('E04','SW AX MC',O(coat='grey',cross=('cross','tau'),hose='dgrey',head='kettle',hat='steel',neck='mail',shoulder='mail',sleeve='mail',hair='hairb',beard=1)),
 'order-knight':('E11','SW',O(coat='white',cross=('cross','latin'),hem=4.2,sleeve='mail',hose='mail',shin='steel',boot='dsteel',head='bascinet',hand='dsteel',shoulder='mail',hair='hairb',beard=1,shield=('heater','white','cross'))),
 'duke-man':('E00','SW SP BW HB A2',O(coat='red',coat2='yellow',halves=1,hem=4,hose='black',boot='dbrown',head='spired',hat='steel',sleeve='red',shoulder='mail',hair='hairr',beard=1,belt='gold')),
 'tatar':('E00','BW SW SP HB A2',O(coat='tblue',trim='fur',hem=6.2,flare=1.7,belt='red',hose='brown',boot='wine',head='tatar',hat='red',hat2='fur',hair='dark',quiver=1,beard=0)),
 'smolensk':('E00','SP SW BW HB A2',O(fringe=1,coat='wine',hem=4.2,bulk=1.08,hose='grey',shin='mail',boot='brown',head='spired',hat='steel',sleeve='wine',shoulder='mail',hair='hair',beard=1,beardlen=1.4)),
 'grove-elder':('E09','QS PT',O(robe=1,coat='linen',hem=11.5,flare=1.55,belt='red',trim='red',hose='linen',boot='brown',head='wreath',hair='hairg',beard=1,beardlen=2.3)),
 # the same dress on other bodies, so that a fight keeps the strength it had
 'order-sergeant':('E00','SW SP BW HB A2',O(coat='grey',cross=('cross','tau'),hem=3.8,hose='dgrey',head='kettle',hat='steel',neck='mail',shoulder='mail',sleeve='mail',hair='hairb',beard=1,belt='belt')),
 'lord-rider':('E04','SW AX MC',O(coat='red',coat2='yellow',halves=1,hem=4,hose='black',boot='dbrown',head='spired',hat='steel',sleeve='red',shoulder='mail',hair='hairr',beard=1,belt='gold')),
 'samogitian-leader':('E07','CL HM FL SW AX MC',O(coat='linen',trim='red',cloak='fur',cloaklen=5,belt='red',shoulder='fur',hose='brown',shin='linen',boot='dbrown',head='furcap',hat='gfur',hair='hairg',beard=1,beardlen=1.6)),
 'grove-keeper':('E17','FL',O(coat='linen',hem=5.5,flare=1.55,belt='red',trim='red',hose='linen',boot='brown',head='wreath',hair='hairg',beard=1,beardlen=1.9)),
 # knights
 'knight-mantle':('E11','SW',O(coat='white',cross=('cross','latin'),cloak='white',hem=5,sleeve='white',hose='grey',boot='dark',head='bare',hair='hairg',beard=1,beardlen=1.6,shoulder='gfur')),
 'knight-helm':('E10','S2',O(coat='white',cross=('cross','latin'),hem=4.6,sleeve='mail',hose='mail',shin='steel',boot='dsteel',head='bascinet',visor=1,hand='dsteel',hat='steel',shoulder='mail')),
 'knight-guest':('E10','S2',O(coat='red',coat2='blue',halves=1,hem=3.4,sleeve='steel',hose='steel',boot='steel',head='great',hat='steel',hand='steel',pauldron='steel',plume='horns',belt='gold')),
 'knight-pole':('E10','S2',O(coat='red',cross=('stripe','latin'),hem=2.8,sleeve='steel',hose='steel',boot='dsteel',head='bascinet',hat='steel',hand='steel',pauldron='steel',plume='white',belt='gold')),
 'knight-late':('E11','SW',O(coat='dsteel',hem=1.6,flare=1.25,sleeve='steel',hose='steel',boot='steel',head='bascinet',visor=1,hat='steel',hand='steel',pauldron='steel',mailmat='steel',belt='belt')),
 'knight-robber':('E11','SW',O(coat='black',hem=3.2,sleeve='dsteel',hose='dsteel',boot='dark',head='bascinet',hat='dsteel',hand='dsteel',pauldron='dsteel',stripe='crossr',hair='hairb',beard=1)),
 # outlaws
 'outlaw-wood':('E03','CL SW',O(coat='dbrown',hem=3.0,hose='grey',boot='dbrown',head='hood',hat='brown',hair='hairb',beard=1,sleeve='dbrown')),
 'outlaw-deserter':('E03','CL SW',O(coat='quilt',hem=2.6,hose='red',shin='grey',boot='dbrown',head='kettle',hat='dsteel',sleeve='quilt',hair='hairb',beard=1,bulk=1.08)),
 'outlaw-pirate':('E03','CL SW',O(coat='blue',hem=1.8,flare=1.3,hose='linen',boot='dbrown',head='scarf',hat='red',sleeve='linen',fore='skin',hair='hairr',beard=1,belt='red')),
 'outlaw-masked':('E03','CL SW',O(coat='soot',hem=3.4,hose='black',boot='dark',head='mask',hat='black',sleeve='black',belt='belt')),
 'outlaw-trapper':('E03','CL SW',O(coat='fur',hem=2.2,hose='brown',shin='linen',boot='dbrown',head='furcap',hat='dbrown',sleeve='linen',fore='skin',shoulder='gfur',fringe=1,hair='hairb',beard=1,beardlen=1.5)),
}
RAMP['stripe']=[15]
PEOPLE['laume']=('E12','SW PT',O(coat='white',trim='blue',hem=10.6,flare=1.75,robe=1,talons=1,belt='blue',hose='white',shin='claw2',boot='claw2',head='long',hair='hairy',sleeve='white'))
RAMP['hairy']=[252,21,20,19]; RAMP['claw2']=[249,18,16]
# ------------------------------------------------------------------ creatures
def put(m,b): m.p+=b.p; m.nr+=b.nr; m.m+=b.m
def quad(ph,parts,hb,sw0=(.15,-.12,-.15,.12),amp=.5):
    """four legs: parts=(front x, back x, half width, thigh r, shin r, upper, lower, materials)"""
    fx,bx,wy,r1,r2,mt,ml,mh=parts; m=Model(); L=hb/2.0
    sw=[amp*math.sin(ph+o) if ph is not None else q for o,q in zip((0,math.pi,math.pi*.9,math.pi*1.9),sw0)]
    for i,(x,y) in enumerate(((fx,wy),(fx,-wy),(bx,wy),(bx,-wy))):
        s=sw[i]; K=V(x+math.sin(s)*L,y,hb-math.cos(s)*L); f=s-(.2 if i>1 else .1)-.5*max(0,math.cos(ph+(0,math.pi,math.pi*.9,math.pi*1.9)[i])) if ph is not None else s-.1
        A=V(K[0]+math.sin(f)*L,y,max(.7,K[2]-math.cos(f)*L)); m.limb((x,y,hb+.6),K,r1,r2*1.15,mt); m.limb(K,A,r2,r2*.8,ml); m.ball(A+V(.3,0,-.1),(1.0,.8,.7),mh)
    return m
RAMP.update(bull=[247,247,248,248],bstripe=[124,125],bmuz=[13,123],bhorn=[15,13,125],hoof=[126,8],elk=[127,134,135,136],elkd=[135,136,137],elkl=[124,125,126],antler=[21,20,19,130],ant2=[21,20,19])
def aurochs(ph=None,head=0,drop=0,lunge=0,rear=0,die=0):
    hb=8.6-die*5; m=Model() if die else quad(ph,(6.3,-7.6,2.5,1.9,1.0,'bull','bull','hoof'),hb)
    if die: [m.limb((x,y,hb-1),(x+4*np.sign(x),y*2.6,1),1.6,.8,'bull') for x in(6,-7) for y in(2.4,-2.4)]
    b=Model(); b.ball((-7.3,0,hb+1.9),(4.3,3.7,3.7),'bull'); b.ball((-1,0,hb+1.8),(7,3.9,3.9),'bull'); b.ball((5.5,0,hb+2.4),(4.3,3.9,4.5),'bull'); b.ball((4.5,0,hb+5.0),(3.4,2,1.8),'bull')
    for x in np.linspace(-10.4,6.5,40): b.ball((x,0,hb+1.8+4.0*math.sqrt(max(.1,1-((x+1.5)/13)**2))+(.9 if 2<x<7 else .15)),(.6,.6,.5),'bstripe')
    b.limb((-11.3,0,hb+3),(-12.6,0,hb-4),.55,.4,'bull'); b.ball((-12.6,0,hb-4.6),(.8,.7,1.3),'bull')
    h=Model(); c=V(12.3+lunge,0,hb+4.0-drop); h.limb(V(8,0,hb+3.4),c,2.9,2.0,'bull'); h.ball(c,(2.1,1.9,2.0),'bull'); h.limb(c+V(.8,0,-.6),c+V(3.4,0,-2.6),1.6,1.15,'bull'); h.ball(c+V(3.9,0,-3.0),(1.0,1.15,.95),'bmuz')
    for y in(1,-1): h.limb(c+V(.2,y*1.6,1.5),c+V(1.0,y*3.9,2.2),.8,.7,'bhorn'); h.limb(c+V(1,y*3.9,2.2),c+V(3.4,y*3.7,3.0),.7,.6,'bhorn'); h.limb(c+V(3.4,y*3.7,3.0),c+V(4.4,y*2.6,4.3),.6,.35,'bhorn'); h.ball(c+V(1.7,y*1.3,.3),.4,'bmuz')
    h.turn(ry(head),(8,0,hb+3)); put(b,h)
    if rear: b.turn(ry(-rear),(-7,0,hb))
    put(m,b); return m
def elk(ph=None,head=0,drop=0,lunge=0,rear=0,die=0,kick=0):
    hb=12.2-die*9.5; m=Model() if die else quad(ph,(5.6,-6.2,1.7,1.6,.8,'elk','elkl','hoof'),hb,amp=.42,sw0=(.1+kick,-.1,-.1,.12))
    if die: [m.limb((x,y,2),(x+6*np.sign(x),y*3.2,1),1.3,.7,'elkl') for x in(5,-6) for y in(1.7,-1.7)]
    b=Model(); b.ball((-6,0,hb+1.6),(3.9,2.9,3.1),'elk'); b.ball((-.5,0,hb+1.9),(6.2,3.0,3.2),'elk'); b.ball((4.9,0,hb+2.9),(3.8,3.0,3.9),'elk'); b.ball((4.0,0,hb+5.2),(2.8,1.6,1.7),'elkd')
    b.limb((-9.5,0,hb+2.5),(-10.3,0,hb+1),.6,.5,'elk')
    h=Model(); c=V(11.0+lunge,0,hb+6.6-drop); h.limb(V(7,0,hb+4.2),c,2.2,1.4,'elk'); h.ball(c,(1.5,1.25,1.4),'elk'); h.limb(c+V(.6,0,-.2),c+V(4.0,0,-2.0),1.15,1.05,'elk'); h.ball(c+V(4.3,0,-2.3),(1.1,1.0,1.1),'elkd'); h.limb(c+V(0,0,-1.6),c+V(-.3,0,-3.6),.7,.5,'elkd')
    for y in(1,-1):                                        # shovel antlers
        h.limb(c+V(-.3,y*.9,1.1),c+V(-.8,y*2.7,2.2),.55,.55,'antler')
        for q,(dx,dy,dz) in enumerate(((-2.6,5.6,4.6),(-1.2,6.2,4.9),(.4,6.0,4.6),(1.9,5.0,3.9))): h.limb(c+V(-.8,y*2.7,2.2),c+V(dx,y*dy,dz),.85,.4,'antler')
        h.limb(c+V(-.5,y*1.2,.8),c+V(-1.2,y*2.3,1.2),.5,.35,'elk')
    h.turn(ry(head),(7,0,hb+4)); put(b,h)
    if rear: b.turn(ry(-rear),(-6,0,hb))
    put(m,b); return m
RAMP.update(pelt=[126,8,247,247],peltl=[124,126,8],weye=[252],fang=[15],snake=[8,247,247,248],belly=[13,123],crown=[252,21],tongue=[253],patch=[249,21])
def werewolf(legs=(0,0),knee=(.5,.5),al=(.5,.3),ar=(.5,.3),lean=.28,jaw=.2,crouch=0,pitch=0):
    m=Model(); hip=14.2-crouch
    for s,sw,kn in zip((1,-1),legs,knee):                  # a wolf's hind legs: knee forward, hock back
        H=V(0,s*2.0,hip); K=H+V(math.sin(sw+.35),0,-math.cos(sw+.35))*6; f=sw+.35-kn-.55; A=K+V(math.sin(f),0,-math.cos(f))*5.6; T=V(A[0]+.9+math.sin(sw)*.6,s*2.1,max(.8,A[2]-3.2)); 
        m.limb(H,K,2.1,1.4,'pelt'); m.limb(K,A,1.25,.85,'pelt'); m.limb(A,T,.85,.8,'pelt'); m.limb(T,T+V(1.9,0,-.1),.9,.7,'pelt')
    b=Model(); b.ball((0,0,hip+1),(2.3,2.6,2.6),'pelt'); b.ball((.3,0,hip+5),(2.3,2.9,3.4),'pelt'); b.ball((.3,0,hip+9),(2.9,4.0,3.2),'pelt'); b.ball((1.5,0,hip+7.2),(1.8,2.2,3.6),'peltl'); b.ball((-1.2,0,hip+10.6),(2.2,3.0,2.0),'pelt')
    b.limb((-2,0,hip+.5),(-4.6,0,hip-3),1.0,1.2,'pelt'); b.limb((-4.6,0,hip-3),(-5.4,0,hip-6),1.2,.5,'pelt')
    h=Model(); c=V(2.2,0,hip+13.2); h.limb(V(.3,0,hip+10.5),c,2.3,1.9,'pelt'); h.ball(c,(1.9,1.8,1.7),'pelt'); h.limb(c+V(1.2,0,-.1),c+V(4.6,0,-.7),1.1,.75,'pelt'); h.ball(c+V(5,0,-.5),(.6,.6,.5),'dark')
    h.limb(c+V(1.0,0,-1.1),c+V(3.9*math.cos(jaw),0,-1.1-4.2*math.sin(jaw)),.75,.5,'peltl'); [h.ball(c+V(3.8,y*.5,-1.5),(.3,.3,.6),'fang') for y in(1,-1)]
    for y in(1,-1): h.limb(c+V(-.4,y*1.1,1.1),c+V(-.9,y*1.6,3.5),.8,.3,'pelt'); h.ball(c+V(1.5,y*1.0,.7),.5,'weye')
    h.turn(ry(-lean*.8),(0,0,hip+10.5)); put(b,h)
    for s,(up,out) in((-1,ar),(1,al)):
        S=V(.6,s*3.7,hip+9.6); d=V(math.sin(up)*math.cos(out),s*math.sin(out),-math.cos(up)*math.cos(out)); E=S+d*5.4; u=up+.7; d2=V(math.sin(u)*math.cos(out*.4),s*math.sin(out*.4),-math.cos(u)*math.cos(out*.4)); Hn=E+d2*5.0
        b.limb(S,E,1.5,1.1,'pelt'); b.limb(E,Hn,1.1,.85,'pelt'); b.ball(Hn,1.1,'pelt'); [b.limb(Hn,Hn+d2*2.1+V(0,k*.9,0),.35,.3,'fang') for k in(-1,0,1)]
    b.turn(ry(lean),(0,0,hip)); put(m,b); return m
def ww_walk(f): t=f/7*2*math.pi; s,c=math.sin(t),math.cos(t); return werewolf((.5*s,-.5*s),(.3+.5*max(0,c),.3+.5*max(0,-c)),(.5-.4*s,.25),(.5+.4*s,.25))
def ww_fight(f): return [lambda:werewolf((.3,-.3),al=(.7,.5),ar=(.9,.4)),lambda:werewolf((.3,-.3),al=(1.2,.6),ar=(2.0,.5),lean=.05,jaw=.5),lambda:werewolf((.3,-.3),al=(1.4,.6),ar=(2.5,.3),lean=0,jaw=.7),lambda:werewolf((.5,-.4),al=(.8,.5),ar=(1.5,.1),lean=.4,jaw=.6),lambda:werewolf((.5,-.4),al=(2.0,.3),ar=(.5,-.1),lean=.5,jaw=.4),lambda:werewolf((.3,-.3),al=(1.0,.3),ar=(.5,.3),lean=.35)][f]()
def ww_die(f):
    if f==0: return werewolf((.5,-.3),(.9,.7),(1.6,1.0),(1.5,1.0),lean=-.1,crouch=2,jaw=.7)
    if f==1: return werewolf((.9,.4),(1.6,1.4),(1.2,.4),(1.2,.4),lean=.7,crouch=5)
    m=werewolf((.1,-.1),(.3,.2),(1.8,.4),(.6,.4),lean=.1); m.turn(ry(math.pi/2),(0,0,0))
    for q in m.p: q[:,0]-=14; q[:,2]+=3
    return m
def snake(t=0,up=6.5,lunge=0,coil=0,die=0,dx=0):
    """the king of the grass snakes: yellow patches behind the head, and a crown"""
    m=Model(); N=90; P=[]
    for i in range(N):
        s=i/(N-1); x=-19+30*s*(1-coil*.45); y=math.sin(s*10-t)*3.6*(1-.55*s)*(1+coil*.5); z=1.5
        if s>.72 and not die: k=(s-.72)/.28; x+=lunge*k*k; z=1.6+up*math.sin(k*math.pi/2); y*=(1-k)
        P.append(V(x+dx,y,z))
    for i,p in enumerate(P):
        s=i/(N-1); r=.45+1.75*min(1,s*2.6)*(1-.15*max(0,s-.7)/.3); m.ball(p,(r,r,r),'snake')
        if s>.35: m.ball(p+V(.5*(s>.8),0,-.35),(r*.8,r*1.0,r*.8),'belly' if s>.78 else 'snake')
    e=P[-1]; h=e+V(1.8,0,.5 if not die else 0); m.limb(e,h,1.9,1.9,'snake'); m.ball(h+V(1.4,0,-.1),(2.1,1.7,1.25),'snake')
    for y in(1,-1): m.ball(h+V(-.9,y*1.5,.1),(1.0,.75,1.0),'patch'); m.ball(h+V(2,y*1.2,.7),.45,'weye')
    if not die: m.limb(h+V(3.2,0,-.3),h+V(5.2+.4*lunge,0,-.6),.35,.3,'tongue')
    for k in range(9): a=k*2*math.pi/9; m.limb(h+V(.5+1.0*math.cos(a),1.0*math.sin(a),1.1),h+V(.5+1.25*math.cos(a),1.25*math.sin(a),2.5),.4,.35,'crown')
    return m
BEASTS={
 'aurochs':('M21',{'WKBE':lambda f:aurochs(f/6*2*math.pi,.04*math.sin(f*2),.4),'CBBE':lambda f:[aurochs(None,.15),aurochs(None,.5,1,-1),aurochs(None,.6,1.6,0),aurochs(None,.2,.4,1.2),aurochs(None,-.25,0,.8,.05),aurochs(None,-.05)][f],'DY':lambda f:aurochs(None,.5,1.5,0,-.1) if f==0 else aurochs(None,.45,0,die=1)}),
 'elk':('M41',{'WKHH':lambda f:elk(f/6*2*math.pi,.05*math.sin(f*2)),'CBHH':lambda f:[elk(None,.2),elk(None,.6,1),elk(None,.95,2,1),elk(None,.5,0,2),elk(None,-.1,0,0,.25,kick=.9),elk(None,0)][f],'DY':lambda f:elk(None,.5,1,0,-.1) if f==0 else elk(None,.6,0,die=1)}),
 'vilkolakis':('M42',{'WKSC':ww_walk,'CBSC':ww_fight,'DY':ww_die}),
 'snake-king':('M22',{'WKTZ':lambda f:snake(f/6*2*math.pi),'CBTZ':lambda f:[snake(0,9,0,.7,dx=4),snake(.5,12,-1,.8,dx=4),snake(1,13,-2,.85,dx=4),snake(1.5,9,4,.8,dx=4),snake(2,5,7,.8,dx=4),snake(2.5,8,3,.8,dx=4),snake(3,9,0,.7,dx=4)][f],'DY':lambda f:snake(1,3,2,.3) if f==0 else snake(2,0,0,0,1)}),
}
def table():
    J=[]
    for n,(c,ws,o) in PEOPLE.items():
        for w in ws.split(): J+=[(n,c,'WK'+w),(n,c,'CB'+w)]
        J.append((n,c,'DY'))
    for n,(c,A) in BEASTS.items(): J+=[(n,c,a) for a in A]
    return J
def frame(n,a,f,N):
    if n in BEASTS: return BEASTS[n][1][a](f),RAMP
    o=PEOPLE[n][2]; w=a[2:]; w='no' if w=='PT' and n=='laume' else w
    return (die(o,f) if a=='DY' else walk(o,f,w,N) if a[:2]=='WK' else fight(o,f,w,N)),RAMP
def job(j):
    n,code,a,g,outdir,pal=j; N=int(g['n']); cw,ch=map(int,g['cell'].split('x')); H=int(g['H']); foot=list(map(int,g['foot'].split(','))); wd=list(map(int,g['widths'].split(',')))
    sheet=np.zeros((ch*8,cw*N),np.uint8); cut=0
    for f in range(N):
        m,R=frame(n,a,f,N); R={k:R[k] for k in set(m.m)}
        for d in range(8):
            big=render(m,d,wd[d]+16,ch,foot[d]+8,H-int(g['baseY'])+(1 if code[0]=='E' else 0),R); big[:,0]=0; big[:,-1]=0
            k=(big>0)&(big!=5); cut=max(cut,int(k[:,:8].sum()+k[:,wd[d]+8:].sum()))
            sheet[d*ch:(d+1)*ch,f*cw:f*cw+wd[d]]=big[:,8:8+wd[d]]
    os.makedirs(f'{outdir}/{n}',exist_ok=True); im=Image.fromarray(sheet,'P'); im.putpalette(pal); im.save(f'{outdir}/{n}/{a}.png',transparency=0); return f'{n} {a} cut {cut}'
if __name__=='__main__':
    geo={}
    for l in open(sys.argv[1]): p=l.split(); geo[p[1]]=dict(x.split('=') for x in p[2:])
    pal=[0]*768
    for l in open(sys.argv[3]): k,r,g,b=map(int,l.split()); pal[3*k:3*k+3]=[r,g,b]
    only=sys.argv[4:]; J=[(n,c,a,geo[c+a],sys.argv[2],pal) for n,c,a in table() if (not only or n in only)]
    with Pool() as p:
        for r in p.imap_unordered(job,J): 
            if int(r.split()[-1])>25: print(r)
